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
                        System.Console.WriteLine("Поки не зроблено.");
                        PauseAndClear();
                        break;

                    case "3":
                        System.Console.WriteLine("Поки не зроблено.");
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

        static void PauseAndClear()
        {
            System.Console.WriteLine();
            System.Console.Write("Натисніть Enter для продовження...");
            System.Console.ReadLine();
            System.Console.Clear();
        }
    }
}