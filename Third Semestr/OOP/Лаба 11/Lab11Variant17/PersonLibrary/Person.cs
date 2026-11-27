using System;

namespace PersonLibrary
{
    public class Person : IInit, IComparable, ICloneable
    {
        protected static Random random = new Random();
        private static string[] names =
        {
            "Иванов", "Петрова", "Сидоров", "Кузнецова",
            "Смирнов", "Попова", "Волков", "Орлова"
        };

        private string name;
        private int age;
        private Passport passport;

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    name = "Без имени";
                else
                    name = value;
            }
        }

        public int Age
        {
            get => age;
            set
            {
                if (value >= 18 && value <= 70)
                    age = value;
                else
                    age = 18;
            }
        }

        public Passport Passport
        {
            get => passport;
            set
            {
                if (value == null)
                    passport = new Passport();
                else
                    passport = value;
            }
        }

        public Person()
        {
            Name = "Без имени";
            Age = 18;
            Passport = new Passport();
        }

        public Person(string name, int age, Passport passport)
        {
            Name = name;
            Age = age;
            Passport = new Passport(passport);
        }

        public Person(Person other)
        {
            Name = other.name;
            Age = other.age;
            Passport = new Passport(other.passport);
        }

        public virtual void Init()
        {
            Name = Input.ReadText("Фамилия: ");
            Age = Input.ReadInt("Возраст (18-70): ", 18, 70);
            passport.Init();
        }

        public virtual void RandomInit()
        {
            Name = names[random.Next(names.Length)];
            Age = random.Next(18, 71);
            passport.RandomInit();
        }

        public virtual void Show()
        {
            Console.WriteLine("Персона: " + ToString());
        }

        public void ShowPlain()
        {
            Console.WriteLine("Персона: " + GetText());
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;
            Person other = (Person)obj;
            return name == other.name && age == other.age && passport.Equals(other.passport);
        }

        public override int GetHashCode()
        {
            return name.GetHashCode() + age + passport.GetHashCode();
        }

        public override string ToString()
        {
            return GetText();
        }

        public int CompareTo(object obj)
        {
            Person other = (Person)obj;
            return string.Compare(name, other.name);
        }

        public virtual object Clone()
        {
            return new Person(this);
        }

        public Person ShallowCopy()
        {
            return (Person)MemberwiseClone();
        }

        private string GetText()
        {
            return $"{name}, возраст {age}, паспорт {passport}";
        }
    }
}
