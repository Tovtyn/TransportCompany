namespace TransportCompany
{
    internal class Program
    {
        static void Main()
        {
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;
            System.Console.InputEncoding = System.Text.Encoding.UTF8;

            bool running = true;

            while (running)
            {
                ShowMenu();
                string? input = System.Console.ReadLine();
                System.Console.WriteLine();

                switch (input?.Trim())
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;

                    case "2":
                        RunTabulationMenuAction();
                        Pause();
                        break;

                    case "3":
                        System.Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;

                    case "0":
                        running = false;
                        System.Console.WriteLine("Роботу завершено.");
                        break;

                    default:
                        System.Console.WriteLine("Помилка: оберіть пункт меню зі списку (0–3).");
                        Pause();
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            System.Console.Clear();
            System.Console.WriteLine("=== ТРАНСПОРТНА КОМПАНІЯ (Лабораторна 8) ===");
            System.Console.WriteLine("1 — Довідка про тему та сутності");
            System.Console.WriteLine("2 — Табулювання вартості перевезення за вагою");
            System.Console.WriteLine("3 — Таблиця перевезень із підсумками по краях");
            System.Console.WriteLine("0 — Вихід");
            System.Console.Write("Ваш вибір: ");
        }

        static void ShowAbout()
        {
            System.Console.WriteLine("Тема: Транспортна компанія");
            System.Console.WriteLine("Сутності: Користувач, Рейс, Пункт призначення (довідник).");
            System.Console.WriteLine("Головна сутність: Рейс.");
            System.Console.WriteLine("Поля сутності «Рейс»:");
            System.Console.WriteLine("  1. int — номер рейсу");
            System.Console.WriteLine("  2. string — водій");
            System.Console.WriteLine("  3. string — автомобіль");
            System.Console.WriteLine("  4. string — пункт відправлення");
            System.Console.WriteLine("  5. int — код — пункт призначення, з довідника");
            System.Console.WriteLine("  6. DateTime — дата");
            System.Console.WriteLine("  7. double — відстань");
            System.Console.WriteLine("  8. double — вага вантажу");
            System.Console.WriteLine("  9. string — витрата пального");
            System.Console.WriteLine("Підсумкова величина: витрата пального на 100 км по кожному автомобілю.");
        }

        static void RunTabulationMenuAction()
        {
            double start = ReadDouble("Введіть початкову вагу вантажу (т): ", 0.1, 1000.0);
            double end = ReadDouble("Введіть кінцеву вагу вантажу (т): ", start, 1000.0);
            double step = ReadDouble("Введіть крок ваги (т): ", 0.05, 500.0);
            double distanceKm = ReadDouble("Введіть відстань рейсу (км): ", 1.0, 10000.0);

            TabulateTransportCost(start, end, step, distanceKm);
        }

        static double CalculateTripCost(double weightTons, double distanceKm)
        {
            double baseRate = 800.0;
            double perKmRate = 12.0;
            double perTonRate = 250.0;
            return baseRate + perKmRate * distanceKm + perTonRate * weightTons;
        }

        static void TabulateTransportCost(double start, double end, double step, double distanceKm)
        {
            System.Console.WriteLine();
            System.Console.WriteLine("Табулювання вартості рейсу залежно від ваги вантажу:");
            System.Console.WriteLine($"{"Вага (т)",10} | {"Вартість (грн)",16}");
            System.Console.WriteLine(new string('-', 29));

            int maxSteps = 10000;
            int count = 0;

            for (double w = start; w <= end + step * 0.0001 && count < maxSteps; w += step)
            {
                double weight = System.Math.Round(w, 4);
                double cost = CalculateTripCost(weight, distanceKm);
                System.Console.WriteLine($"{weight,10:F2} | {cost,16:F2}");
                count++;
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();

                if (!int.TryParse(raw, out int value))
                {
                    System.Console.WriteLine("Помилка: введіть ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    System.Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();
                string normalized = raw is null ? string.Empty : raw.Trim().Replace(',', '.');

                if (!double.TryParse(normalized, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double value) || double.IsNaN(value) || double.IsInfinity(value))
                {
                    System.Console.WriteLine("Помилка: введіть коректне число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    System.Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static void Pause()
        {
            System.Console.WriteLine();
            System.Console.Write("Натисніть Enter для продовження...");
            System.Console.ReadLine();
        }
    }
}