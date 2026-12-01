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
                System.Console.Clear();
                System.Console.WriteLine("=== ТРАНСПОРТНА КОМПАНІЯ (Лабораторна 7) ===");
                System.Console.WriteLine("1 — Довідка про тему та сутності");
                System.Console.WriteLine("2 — Табулювання вартості перевезення за вагою");
                System.Console.WriteLine("3 — Таблиця перевезень із підсумками по краях");
                System.Console.WriteLine("0 — Вихід");
                System.Console.Write("Ваш вибір: ");

                string? input = System.Console.ReadLine();
                System.Console.WriteLine();

                switch (input?.Trim())
                {
                    case "1":
                        ShowAbout();
                        PauseAndClear();
                        break;

                    case "2":
                        TabulateTransportCost();
                        PauseAndClear();
                        break;

                    case "3":
                        ShowSummaryTable();
                        PauseAndClear();
                        break;

                    case "0":
                        running = false;
                        System.Console.WriteLine("Роботу завершено.");
                        break;

                    default:
                        System.Console.WriteLine("Помилка: оберіть пункт меню зі списку (0–3).");
                        PauseAndClear();
                        break;
                }
            }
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

        static void TabulateTransportCost()
        {
            double startWeight = 1.0;
            double step = 0.5;
            int rows = 10;

            System.Console.WriteLine("Табулювання вартості рейсу залежно від ваги вантажу:");
            System.Console.WriteLine($"{"Вага (т)",10} | {"Вартість (грн)",16}");
            System.Console.WriteLine(new string('-', 29));

            for (int i = 0; i < rows; i++)
            {
                double weight = startWeight + i * step;
                double cost = 1200.0 + 350.0 * weight;
                System.Console.WriteLine($"{weight,10:F1} | {cost,16:F2}");
            }
        }

        static void ShowSummaryTable()
        {
            System.Console.Write("Введіть кількість рядків (наприклад, напрямків/авто): ");
            if (!int.TryParse(System.Console.ReadLine(), out int rows) || rows <= 0)
            {
                System.Console.WriteLine("Помилка: кількість рядків має бути цілим числом більшим за 0.");
                return;
            }

            System.Console.Write("Введіть кількість стовпців (наприклад, днів/місяців): ");
            if (!int.TryParse(System.Console.ReadLine(), out int cols) || cols <= 0)
            {
                System.Console.WriteLine("Помилка: кількість стовпців має бути цілим числом більшим за 0.");
                return;
            }

            double[,] data = new double[rows, cols];
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    data[r, c] = System.Math.Round((r + 1) * 1.5 + (c + 1) * 0.5, 1);
                }
            }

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

        static void PauseAndClear()
        {
            System.Console.WriteLine();
            System.Console.Write("Натисніть Enter для продовження...");
            System.Console.ReadLine();
            System.Console.Clear();
        }
    }
}