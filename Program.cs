namespace TransportCompany
{
    internal class Program
    {
        static void Main()
        {
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;
            System.Console.InputEncoding = System.Text.Encoding.UTF8;

            const int capacity = 100;
            int[] tripIds = new int[capacity];
            string[] drivers = new string[capacity];
            string[] vehicles = new string[capacity];
            string[] origins = new string[capacity];
            int[] destinationIds = new int[capacity];
            System.DateTime[] tripDates = new System.DateTime[capacity];
            double[] distances = new double[capacity];
            double[] cargoWeights = new double[capacity];
            string[] fuelConsumptions = new string[capacity];

            int count = 0;
            int nextId = 1;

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
                        double start = ReadDouble("Введіть початкову вагу вантажу (т): ", 0.1, 1000.0);
                        double end = ReadDouble("Введіть кінцеву вагу вантажу (т): ", start, 1000.0);
                        double step = ReadDouble("Введіть крок ваги (т): ", 0.05, 500.0);
                        double distanceKm = ReadDouble("Введіть відстань рейсу (км): ", 1.0, 10000.0);
                        TabulateTransportCost(start, end, step, distanceKm);
                        Pause();
                        break;

                    case "3":
                        int rows = ReadInt("Введіть кількість рядків: ", 1, 50);
                        int cols = ReadInt("Введіть кількість стовпців: ", 1, 50);
                        double[,] data = BuildSampleMatrix(rows, cols);
                        PrintSummaryTable(data, rows, cols);
                        Pause();
                        break;

                    case "4":
                        AddTripRecord(
                            tripIds,
                            drivers,
                            vehicles,
                            origins,
                            destinationIds,
                            tripDates,
                            distances,
                            cargoWeights,
                            fuelConsumptions,
                            ref count,
                            ref nextId,
                            capacity);
                        Pause();
                        break;

                    case "5":
                        PrintTripsTable(
                            tripIds,
                            drivers,
                            vehicles,
                            origins,
                            destinationIds,
                            tripDates,
                            distances,
                            cargoWeights,
                            fuelConsumptions,
                            count);
                        Pause();
                        break;

                    case "6":
                        SeedSampleTrips(
                            tripIds,
                            drivers,
                            vehicles,
                            origins,
                            destinationIds,
                            tripDates,
                            distances,
                            cargoWeights,
                            fuelConsumptions,
                            ref count,
                            ref nextId,
                            capacity);
                        Pause();
                        break;

                    case "0":
                        running = false;
                        System.Console.WriteLine("Роботу завершено.");
                        break;

                    default:
                        System.Console.WriteLine("Помилка: оберіть пункт меню зі списку (0–6).");
                        Pause();
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            System.Console.Clear();
            System.Console.WriteLine("=== ТРАНСПОРТНА КОМПАНІЯ (Лабораторна 10) ===");
            System.Console.WriteLine("1 — Довідка про тему та сутності");
            System.Console.WriteLine("2 — Табулювання вартості перевезення за вагою");
            System.Console.WriteLine("3 — Таблиця перевезень із підсумками по краях");
            System.Console.WriteLine("4 — Додати рейс");
            System.Console.WriteLine("5 — Показати всі рейси");
            System.Console.WriteLine("6 — Заповнити тестовими рейсами");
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
            int stepCount = 0;

            for (double w = start; w <= end + step * 0.0001 && stepCount < maxSteps; w += step)
            {
                double weight = System.Math.Round(w, 4);
                double cost = CalculateTripCost(weight, distanceKm);
                System.Console.WriteLine($"{weight,10:F2} | {cost,16:F2}");
                stepCount++;
            }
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

        static void AddTripRecord(
            int[] tripIds,
            string[] drivers,
            string[] vehicles,
            string[] origins,
            int[] destinationIds,
            System.DateTime[] tripDates,
            double[] distances,
            double[] cargoWeights,
            string[] fuelConsumptions,
            ref int count,
            ref int nextId,
            int capacity)
        {
            if (count >= capacity)
            {
                System.Console.WriteLine("Сховище заповнене (досягнуто ліміту записів). Додавання неможливе.");
                return;
            }

            string driver = ReadNonEmptyString("Введіть прізвище та ініціали водія: ", 2);
            string vehicle = ReadNonEmptyString("Введіть автомобіль: ", 2);
            string origin = ReadNonEmptyString("Введіть пункт відправлення: ", 2);
            int destinationId = ReadInt("Введіть код пункту призначення: ", 1, 100000);
            System.DateTime date = ReadDate("Введіть дату рейсу (dd.MM.yyyy): ");
            double distance = ReadDouble("Введіть відстань (км): ", 0.1, 20000.0);
            double cargoWeight = ReadDouble("Введіть вагу вантажу (т): ", 0.0, 5000.0);
            string fuelConsumption = ReadFuelConsumption("Введіть витрату пального (л/100 км): ");

            tripIds[count] = nextId;
            drivers[count] = driver;
            vehicles[count] = vehicle;
            origins[count] = origin;
            destinationIds[count] = destinationId;
            tripDates[count] = date;
            distances[count] = distance;
            cargoWeights[count] = cargoWeight;
            fuelConsumptions[count] = fuelConsumption;

            nextId++;
            count++;

            System.Console.WriteLine($"Рейс додано. Присвоєний номер: {tripIds[count - 1]}.");
        }

        static void SeedSampleTrips(
            int[] tripIds,
            string[] drivers,
            string[] vehicles,
            string[] origins,
            int[] destinationIds,
            System.DateTime[] tripDates,
            double[] distances,
            double[] cargoWeights,
            string[] fuelConsumptions,
            ref int count,
            ref int nextId,
            int capacity)
        {
            string[] sampleDrivers = { "Коваленко О.І.", "Мельник В.П.", "Шевченко М.А.", "Бондар Т.С.", "Ткаченко І.В.", "Кравчук Р.О." };
            string[] sampleVehicles = { "MAN TGX", "Volvo FH16", "DAF XF", "MAN TGX", "Scania R500", "Volvo FH16" };
            string[] sampleOrigins = { "Київ", "Львів", "Одеса", "Дніпро", "Харків", "Ужгород" };
            int[] sampleDestinations = { 101, 102, 103, 104, 105, 106 };
            System.DateTime[] sampleDates =
            {
                new System.DateTime(2026, 11, 10),
                new System.DateTime(2026, 11, 12),
                new System.DateTime(2026, 11, 15),
                new System.DateTime(2026, 11, 18),
                new System.DateTime(2026, 11, 20),
                new System.DateTime(2026, 11, 22)
            };
            double[] sampleDistances = { 460.0, 540.0, 475.0, 390.0, 485.0, 810.0 };
            double[] sampleWeights = { 18.5, 22.0, 14.2, 19.8, 16.4, 21.5 };
            string[] sampleFuel = { "28.4", "31.2", "26.5", "29.0", "27.8", "32.1" };

            int added = 0;

            for (int i = 0; i < sampleDrivers.Length; i++)
            {
                if (count >= capacity)
                {
                    System.Console.WriteLine("Досягнуто місткість сховища під час заповнення тестовими даними.");
                    break;
                }

                tripIds[count] = nextId;
                drivers[count] = sampleDrivers[i];
                vehicles[count] = sampleVehicles[i];
                origins[count] = sampleOrigins[i];
                destinationIds[count] = sampleDestinations[i];
                tripDates[count] = sampleDates[i];
                distances[count] = sampleDistances[i];
                cargoWeights[count] = sampleWeights[i];
                fuelConsumptions[count] = sampleFuel[i];

                nextId++;
                count++;
                added++;
            }

            System.Console.WriteLine($"Додано тестових записів: {added}. Усього в сховищі: {count}.");
        }

        static double CalculateAverageFuelPer100Km(string[] fuelConsumptions, int count)
        {
            if (count <= 0)
            {
                return 0.0;
            }

            double totalFuel = 0.0;
            int validCount = 0;

            for (int i = 0; i < count; i++)
            {
                string normalized = fuelConsumptions[i] is null ? string.Empty : fuelConsumptions[i].Trim().Replace(',', '.');
                if (double.TryParse(
                    normalized,
                    System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double value) &&
                    !double.IsNaN(value) &&
                    !double.IsInfinity(value))
                {
                    totalFuel += value;
                    validCount++;
                }
            }

            if (validCount == 0)
            {
                return 0.0;
            }

            return totalFuel / validCount;
        }

        static void PrintTripsTable(
            int[] tripIds,
            string[] drivers,
            string[] vehicles,
            string[] origins,
            int[] destinationIds,
            System.DateTime[] tripDates,
            double[] distances,
            double[] cargoWeights,
            string[] fuelConsumptions,
            int count)
        {
            if (count == 0)
            {
                System.Console.WriteLine("Сховище порожнє. Немає жодного рейсу для відображення.");
                return;
            }

            System.Console.WriteLine($"{"№",4} | {"Водій",-16} | {"Авто",-14} | {"Відправлення",-14} | {"Пункт",5} | {"Дата",10} | {"Км",7} | {"Тонн",6} | {"Витрата",9}");
            System.Console.WriteLine(new string('-', 99));

            for (int i = 0; i < count; i++)
            {
                string dateStr = tripDates[i].ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);
                System.Console.WriteLine($"{tripIds[i],4} | {drivers[i],-16} | {vehicles[i],-14} | {origins[i],-14} | {destinationIds[i],5} | {dateStr,10} | {distances[i],7:F1} | {cargoWeights[i],6:F1} | {fuelConsumptions[i],9}");
            }

            System.Console.WriteLine(new string('-', 99));
            double avgFuel = CalculateAverageFuelPer100Km(fuelConsumptions, count);
            System.Console.WriteLine($"Усього записів: {count}. Середня витрата пального на 100 км по автопарку: {avgFuel:F2} л/100 км");
        }

        static string ReadNonEmptyString(string prompt, int minLength)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();
                string value = raw is null ? string.Empty : raw.Trim();

                if (value.Length < minLength)
                {
                    System.Console.WriteLine($"Помилка: значення має містити щонайменше {minLength} символи.");
                    continue;
                }

                return value;
            }
        }

        static System.DateTime ReadDate(string prompt)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();
                string value = raw is null ? string.Empty : raw.Trim();

                if (!System.DateTime.TryParseExact(
                    value,
                    "dd.MM.yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out System.DateTime parsedDate))
                {
                    System.Console.WriteLine("Помилка: введіть коректну дату у форматі dd.MM.yyyy.");
                    continue;
                }

                if (parsedDate.Date > System.DateTime.Today)
                {
                    System.Console.WriteLine("Помилка: дата рейсу не може бути в майбутньому.");
                    continue;
                }

                return parsedDate;
            }
        }

        static string ReadFuelConsumption(string prompt)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();
                string normalized = raw is null ? string.Empty : raw.Trim().Replace(',', '.');

                if (!double.TryParse(
                    normalized,
                    System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double parsedFuel) ||
                    double.IsNaN(parsedFuel) ||
                    double.IsInfinity(parsedFuel) ||
                    parsedFuel <= 0 ||
                    parsedFuel > 200)
                {
                    System.Console.WriteLine("Помилка: введіть додатне число витрати пального (до 200).");
                    continue;
                }

                return parsedFuel.ToString("F1", System.Globalization.CultureInfo.InvariantCulture);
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

                if (!double.TryParse(
                    normalized,
                    System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double value) ||
                    double.IsNaN(value) ||
                    double.IsInfinity(value))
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