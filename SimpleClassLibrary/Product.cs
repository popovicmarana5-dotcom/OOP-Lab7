using System;
using System.Globalization;

namespace SimpleClassLibrary
{
    public class Product
    {
        private string name = "Undefined";
        private double price;
        private Currency cost = new Currency();
        private int quantity;
        private string producer = "Undefined";
        private double weight;         // кг
        private double expirationDays; // базове зберігання терміну придатності в добах

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double Price
        {
            get { return price; }
            set { price = value; }
        }

        public Currency Cost
        {
            get { return cost; }
            set { cost = value; }
        }

        public int Quantity
        {
            get { return quantity; }
            set { quantity = value; }
        }

        public string Producer
        {
            get { return producer; }
            set { producer = value; }
        }

        public double Weight
        {
            get { return weight; }
            set { weight = value; }
        }

        // Властивості терміну придатності (доба, місяці по 30 діб, роки по 365 діб)
        public double ExpirationDays
        {
            get { return expirationDays; }
            set { if (value >= 0) expirationDays = value; }
        }

        public double ExpirationMonths
        {
            get { return expirationDays / 30.0; }
            set { if (value >= 0) expirationDays = value * 30.0; }
        }

        public double ExpirationYears
        {
            get { return expirationDays / 365.0; }
            set { if (value >= 0) expirationDays = value * 365.0; }
        }

        public Product()
        {
            name = "Невідомий товар";
            price = 0;
            cost = new Currency();
            quantity = 0;
            producer = "Невідомо";
            weight = 0;
            expirationDays = 0;
        }

        public Product(string name, double price, Currency cost, int quantity, string producer, double weight, double expirationDays = 0)
        {
            this.name = name;
            this.price = price;
            this.cost = cost;
            this.quantity = quantity;
            this.producer = producer;
            this.weight = weight;
            this.expirationDays = expirationDays >= 0 ? expirationDays : 0;
        }

        public Product(string name, double price, Currency cost)
        {
            this.name = name;
            this.price = price;
            this.cost = cost;
            quantity = 0;
            producer = "Невідомо";
            weight = 0;
            expirationDays = 0;
        }

        public Product(Product other)
        {
            name = other.name;
            price = other.price;
            cost = new Currency(other.cost);
            quantity = other.quantity;
            producer = other.producer;
            weight = other.weight;
            expirationDays = other.expirationDays;
        }

        public double GetPriceInUAH()
        {
            return price * cost.ExRate;
        }

        public double GetWeightInPounds()
        {
            return weight * 2.20462;
        }

        // Метод для введення терміну придатності з клавіатури з вибором одиниць вимірювання
        public void InputExpirationDate()
        {
            Console.WriteLine("Оберіть одиниці вимірювання терміну придатності:");
            Console.WriteLine("  1 - у добах");
            Console.WriteLine("  2 - у місяцях (1 місяць = 30 діб)");
            Console.WriteLine("  3 - у роках (1 рік = 365 діб)");

            int unitChoice;
            while (true)
            {
                Console.Write("Ваш вибір (1..3): ");
                if (int.TryParse(Console.ReadLine(), out unitChoice) && unitChoice >= 1 && unitChoice <= 3)
                    break;
                Console.WriteLine("Некоректний вибір. Введіть 1, 2 або 3.");
            }

            double val;
            while (true)
            {
                Console.Write("Введіть значення терміну придатності: ");
                string s = (Console.ReadLine() ?? "").Replace(',', '.');
                if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out val) && val >= 0)
                    break;
                Console.WriteLine("Некоректне значення, спробуйте ще раз.");
            }

            switch (unitChoice)
            {
                case 1:
                    ExpirationDays = val;
                    break;
                case 2:
                    ExpirationMonths = val;
                    break;
                case 3:
                    ExpirationYears = val;
                    break;
            }
        }

        // Метод для виведення терміну придатності в усіх трьох одиницях вимірювання
        public string GetExpirationInfo()
        {
            return $"Термін придатності: {ExpirationDays:F1} діб | {ExpirationMonths:F2} міс. | {ExpirationYears:F2} р.";
        }

        public override string ToString()
        {
            return $"Товар: {name}\n" +
                   $"  Ціна: {price:F2} {cost.Name}\n" +
                   $"  Валюта: {cost}\n" +
                   $"  Кількість на складі: {quantity}\n" +
                   $"  Виробник: {producer}\n" +
                   $"  Вага: {weight:F3} кг\n" +
                   $"  {GetExpirationInfo()}";
        }
    }
}
