using System;

namespace PersonLibrary
{
    public class Engineer : Employee
    {
        public static readonly string[] Departments = { "Проектный", "Технический", "Качества" };

        private string department;

        public string Department
        {
            get => department;
            set
            {
                if (Array.IndexOf(Departments, value) >= 0)
                    department = value;
                else
                    department = Departments[0];
            }
        }

        public Engineer() : base()
        {
            Department = Departments[0];
        }

        public Engineer(string name, int age, Passport passport, int experience, string department)
            : base(name, age, passport, experience)
        {
            Department = department;
        }

        public Engineer(Engineer other) : base(other)
        {
            Department = other.department;
        }

        public override void Init()
        {
            base.Init();
            int number = Input.ReadInt("Отдел (1 - Проектный, 2 - Технический, 3 - Качества): ", 1, 3);
            Department = Departments[number - 1];
        }

        public override void RandomInit()
        {
            base.RandomInit();
            Department = Departments[random.Next(Departments.Length)];
        }

        public override void Show()
        {
            Console.WriteLine("Инженер: " + ToString());
        }

        public new void ShowPlain()
        {
            Show();
        }

        public override bool Equals(object obj)
        {
            return base.Equals(obj) && department == ((Engineer)obj).department;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode() + department.GetHashCode();
        }

        public override string ToString()
        {
            return base.ToString() + $", отдел {department}";
        }

        public override object Clone()
        {
            return new Engineer(this);
        }
    }
}
