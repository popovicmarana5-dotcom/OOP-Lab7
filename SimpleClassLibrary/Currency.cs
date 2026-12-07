using System;

namespace SimpleClassLibrary
{
    public class Currency
    {
        private string name = "Undefined";
        private double exRate;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double ExRate
        {
            get { return exRate; }
            set { exRate = value; }
        }

        public Currency()
        {
            name = "UAH";
            exRate = 1.0;
        }

        public Currency(string name, double exRate)
        {
            this.name = name;
            this.exRate = exRate;
        }

        public Currency(string name)
        {
            this.name = name;
            this.exRate = 1.0;
        }

        public Currency(Currency other)
        {
            name = other.name;
            exRate = other.exRate;
        }

        public override string ToString()
        {
            return $"{name} (курс: {exRate:F2} грн)";
        }
    }
}
