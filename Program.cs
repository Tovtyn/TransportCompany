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
                        RunSummaryTableMenuAction();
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

        static void RunSummaryTableMenuAction()
        {
            int rows = ReadInt("Введіть кількість рядків: ", 1, 50);
            int cols = ReadInt("Введіть кількість стовпців: ", 1, 50);

            double[,] data = BuildSampleMatrix(rows, cols);
            PrintSummaryTable(data, rows, cols);
        }

        static double[,] BuildSampleMatrix(int rows, int cols)
        {
            double[,] data = new double[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    data[r, c] = System.Math.Round((r + 1) * 1.5 + (c + 1) * 0.5, 1);
                }
            }

            return data;
        }

        static void PrintSummaryTable(double[,] data, int rows, int cols)
        {
            const int colWidth = 10;
            const int rowHeaderWidth = 10;
            const int totalColWidth = 12;

            System.Console.WriteLine();
            System.Console.Write($"{"Рядок",rowHeaderWidth}");
            for (int c = 0; c < cols; c++)
            {
                System.Console.Write($" | {$"Стовп {c + 1}",colWidth}");
            }
            System.Console.WriteLine($" | {"Разом",totalColWidth}");

            int lineLength = rowHeaderWidth + cols * (colWidth + 3) + (totalColWidth + 3);
            System.Console.WriteLine(new string('-', lineLength));

            double[] colTotals = new double[cols];
            double grandTotal = 0;

            for (int r = 0; r < rows; r++)
            {
                double rowSum = 0;
                System.Console.Write($"{$"Рядок {r + 1}",rowHeaderWidth}");

                for (int c = 0; c < cols; c++)
                {
                    double val = data[r, c];
                    rowSum += val;
                    colTotals[c] += val;
                    System.Console.Write($" | {val,colWidth:F1}");
                }

                grandTotal += rowSum;
                System.Console.WriteLine($" | {rowSum,totalColWidth:F1}");
            }

            System.Console.WriteLine(new string('-', lineLength));
            System.Console.Write($"{"Разом",rowHeaderWidth}");

            for (int c = 0; c < cols; c++)
            {
                System.Console.Write($" | {colTotals[c],colWidth:F1}");
            }

            System.Console.WriteLine($" | {grandTotal,totalColWidth:F1}");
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