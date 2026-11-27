using System;

namespace PersonLibrary
{
    public class Employee : Person
    {
        private int experience;

        public int Experience
        {
            get => experience;
            set
            {
                if (value >= 0 && value <= Age - 18)
                    experience = value;
                else
                    experience = 0;
            }
        }

        public Person BasePerson => new Person(Name, Age, Passport);

        public Employee() : base()
        {
            Experience = 0;
        }

        public Employee(string name, int age, Passport passport, int experience)
            : base(name, age, passport)
        {
            Experience = experience;
        }

        public Employee(Employee other) : base(other)
        {
            Experience = other.experience;
        }

        public override void Init()
        {
            base.Init();
            Experience = Input.ReadInt($"Стаж (0-{Age - 18}): ", 0, Age - 18);
        }

        public override void RandomInit()
        {
            base.RandomInit();
            Experience = random.Next(0, Age - 17);
        }

        public override void Show()
        {
            Console.WriteLine("Служащий: " + ToString());
        }

        public new void ShowPlain()
        {
            Show();
        }

        public override bool Equals(object obj)
        {
            return base.Equals(obj) && experience == ((Employee)obj).experience;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode() + experience;
        }

        public override string ToString()
        {
            return base.ToString() + $", стаж {experience}";
        }

        public override object Clone()
        {
            return new Employee(this);
        }
    }
}
