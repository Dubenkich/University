using System;

namespace PersonLibrary
{
    public class Passport : IInit
    {
        private static Random random = new Random();
        private static string[] cities = { "Пермь", "Казань", "Москва", "Самара" };

        private int number;
        private string city;

        public int Number
        {
            get => number;
            set
            {
                if (value >= 100000 && value <= 999999)
                    number = value;
                else
                    number = 100000;
            }
        }

        public string City
        {
            get => city;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    city = "Нет города";
                else
                    city = value;
            }
        }

        public Passport()
        {
            Number = 100000;
            City = "Нет города";
        }

        public Passport(int number, string city)
        {
            Number = number;
            City = city;
        }

        public Passport(Passport other)
        {
            Number = other.number;
            City = other.city;
        }

        public void Init()
        {
            Number = Input.ReadInt("Номер паспорта (100000-999999): ", 100000, 999999);
            City = Input.ReadText("Город: ");
        }

        public void RandomInit()
        {
            Number = random.Next(100000, 1000000);
            City = cities[random.Next(cities.Length)];
        }

        public void Show()
        {
            Console.WriteLine("Паспорт: " + ToString());
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;
            Passport other = (Passport)obj;
            return number == other.number && city == other.city;
        }

        public override int GetHashCode()
        {
            return number + city.GetHashCode();
        }

        public override string ToString()
        {
            return $"{number} ({city})";
        }
    }
}
