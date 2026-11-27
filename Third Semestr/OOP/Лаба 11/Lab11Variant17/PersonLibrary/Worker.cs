using System;

namespace PersonLibrary
{
    public class Worker : Employee
    {
        private int workshop;
        private int rank;

        public int Workshop
        {
            get => workshop;
            set
            {
                if (value >= 1 && value <= 5)
                    workshop = value;
                else
                    workshop = 1;
            }
        }

        public int Rank
        {
            get => rank;
            set
            {
                if (value >= 1 && value <= 6)
                    rank = value;
                else
                    rank = 1;
            }
        }

        public Worker() : base()
        {
            Workshop = 1;
            Rank = 1;
        }

        public Worker(string name, int age, Passport passport, int experience, int workshop, int rank)
            : base(name, age, passport, experience)
        {
            Workshop = workshop;
            Rank = rank;
        }

        public Worker(Worker other) : base(other)
        {
            Workshop = other.workshop;
            Rank = other.rank;
        }

        public override void Init()
        {
            base.Init();
            Workshop = Input.ReadInt("Цех (1-5): ", 1, 5);
            Rank = Input.ReadInt("Разряд (1-6): ", 1, 6);
        }

        public override void RandomInit()
        {
            base.RandomInit();
            Workshop = random.Next(1, 6);
            Rank = random.Next(1, 7);
        }

        public override void Show()
        {
            Console.WriteLine("Рабочий: " + ToString());
        }

        public new void ShowPlain()
        {
            Show();
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj))
                return false;
            Worker other = (Worker)obj;
            return workshop == other.workshop && rank == other.rank;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode() + workshop + rank;
        }

        public override string ToString()
        {
            return base.ToString() + $", цех {workshop}, разряд {rank}";
        }

        public override object Clone()
        {
            return new Worker(this);
        }
    }
}
