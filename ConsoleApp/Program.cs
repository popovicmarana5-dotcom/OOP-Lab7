using System;
using System.Globalization;
using System.Text;
using SimpleClassLibrary;

namespace ConsoleApp
{
    internal class Program
    {
        static int ReadInt(string prompt, int min = int.MinValue)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int v) && v >= min)
                    return v;
                Console.WriteLine("Некоректне значення, спробуйте ще раз.");
            }
        }

        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = (Console.ReadLine() ?? "").Replace(',', '.');
                if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= 0)
                    return v;
                Console.WriteLine("Некоректне значення, спробуйте ще раз.");
            }
        }

        static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s))
                    return s.Trim();
                Console.WriteLine("Рядок не може бути порожнім.");
            }
        }

        static Product[] ReadProducts(int n)
        {
            Product[] products = new Product[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Товар #{i + 1} ---");
                string name = ReadString("Назва товару: ");
                double price = ReadDouble("Ціна одиниці товару: ");

                Console.WriteLine("Валюта:");
                string curName = ReadString("  Назва валюти: ");
                double exRate = ReadDouble("  Курс (грн за 1 одиницю валюти): ");
                Currency currency = new Currency(curName, exRate);

                int quantity = ReadInt("Кількість на складі: ", 0);
                string producer = ReadString("Виробник: ");
                double weight = ReadDouble("Вага одиниці товару (кг): ");

                Product p = new Product(name, price, currency, quantity, producer, weight);
                p.InputExpirationDate(); // Введення терміну придатності через меню вибору одиниць

                products[i] = p;
            }
            return products;
        }

        static void PrintProduct(Product p)
        {
            Console.WriteLine(p);
            Console.WriteLine($"  Ціна в гривнях: {p.GetPriceInUAH():F2} грн");
            Console.WriteLine($"  Вага у фунтах: {p.GetWeightInPounds():F3} lb");
        }

        static void PrintAll(Product[]? products)
        {
            if (products == null || products.Length == 0)
            {
                Console.WriteLine("Масив порожній. Спочатку введіть дані (пункт 1).");
                return;
            }
            for (int i = 0; i < products.Length; i++)
            {
                Console.WriteLine($"\n[{i + 1}]");
                PrintProduct(products[i]);
            }
        }

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Product[]? products = null;
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n========== МЕНЮ (OOPLab7) ==========");
                Console.WriteLine("1 - Ввести масив товарів з клавіатури");
                Console.WriteLine("2 - Вивести один товар (за номером)");
                Console.WriteLine("3 - Вивести всі товари");
                Console.WriteLine("4 - Демонстрація конструкторів (за замовч. / скорочений / копіювання)");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        int n = ReadInt("Кількість товарів n: ", 1);
                        products = ReadProducts(n);
                        break;

                    case "2":
                        if (products == null)
                        {
                            Console.WriteLine("Спочатку введіть дані (пункт 1).");
                            break;
                        }
                        int idx = ReadInt($"Номер товару (1..{products.Length}): ", 1);
                        if (idx > products.Length)
                            Console.WriteLine("Немає товару з таким номером.");
                        else
                            PrintProduct(products[idx - 1]);
                        break;

                    case "3":
                        PrintAll(products);
                        break;

                    case "4":
                        Product def = new Product();
                        Product shortP = new Product("Молоко", 40, new Currency("UAH")) { ExpirationDays = 14 };
                        Product src = new Product("Ноутбук", 800, new Currency("USD", 41.5), 5, "Lenovo", 2.1, 730);
                        Product copy = new Product(src);
                        copy.Name = "Ноутбук (копія)";
                        copy.Cost.ExRate = 42.0;
                        copy.ExpirationYears = 3;

                        Console.WriteLine("\nКонструктор за замовчуванням:");
                        PrintProduct(def);
                        Console.WriteLine("\nСкорочений конструктор (14 діб):");
                        PrintProduct(shortP);
                        Console.WriteLine("\nОригінал (730 діб = 2 роки):");
                        PrintProduct(src);
                        Console.WriteLine("\nКопія (змінено назву, курс та термін на 3 роки):");
                        PrintProduct(copy);
                        break;

                    case "0":
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Невідомий пункт меню.");
                        break;
                }
            }
        }
    }
}
