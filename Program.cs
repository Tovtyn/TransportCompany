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

                    case "2":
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

                    case "3":
                        SearchTripsMenu(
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

                    case "4":
                        EditTripRecord(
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

                    case "5":
                        DeleteTripRecord(
                            tripIds,
                            drivers,
                            vehicles,
                            origins,
                            destinationIds,
                            tripDates,
                            distances,
                            cargoWeights,
                            fuelConsumptions,
                            ref count);
                        Pause();
                        break;

                    case "6":
                        ShowSummaryReport(
                            tripIds,
                            distances,
                            fuelConsumptions,
                            count);
                        Pause();
                        break;

                    case "7":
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

                    case "8":
                        ShowAbout();
                        Pause();
                        break;

                    case "0":
                        running = false;
                        System.Console.WriteLine("Роботу завершено.");
                        break;

                    default:
                        System.Console.WriteLine("Помилка: оберіть пункт меню зі списку (0–8).");
                        Pause();
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            System.Console.Clear();
            System.Console.WriteLine("=== ТРАНСПОРТНА КОМПАНІЯ ===");
            System.Console.WriteLine("1 — Показати всі рейси");
            System.Console.WriteLine("2 — Додати рейс");
            System.Console.WriteLine("3 — Знайти рейс за умовою");
            System.Console.WriteLine("4 — Змінити рейс");
            System.Console.WriteLine("5 — Видалити рейс");
            System.Console.WriteLine("6 — Підсумки");
            System.Console.WriteLine("7 — Заповнити тестовими рейсами");
            System.Console.WriteLine("8 — Довідка про тему та сутності");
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

        static void CalculateSinglePassSummary(
            int[] tripIds,
            double[] distances,
            string[] fuelConsumptions,
            int count,
            out int totalRecords,
            out double averageFuelPer100Km,
            out double maxDistance,
            out int maxDistanceTripId,
            out double minDistance,
            out int minDistanceTripId,
            out double averageDistance)
        {
            totalRecords = count;

            if (count <= 0)
            {
                averageFuelPer100Km = 0.0;
                maxDistance = 0.0;
                maxDistanceTripId = -1;
                minDistance = 0.0;
                minDistanceTripId = -1;
                averageDistance = 0.0;
                return;
            }

            double distanceSum = 0.0;
            double fuelSum = 0.0;
            int validFuelCount = 0;

            maxDistance = distances[0];
            maxDistanceTripId = tripIds[0];
            minDistance = distances[0];
            minDistanceTripId = tripIds[0];

            for (int i = 0; i < count; i++)
            {
                double currentDistance = distances[i];
                distanceSum += currentDistance;

                if (currentDistance > maxDistance)
                {
                    maxDistance = currentDistance;
                    maxDistanceTripId = tripIds[i];
                }

                if (currentDistance < minDistance)
                {
                    minDistance = currentDistance;
                    minDistanceTripId = tripIds[i];
                }

                if (TryParseFuelValue(fuelConsumptions[i], out double fuelVal))
                {
                    fuelSum += fuelVal;
                    validFuelCount++;
                }
            }

            averageDistance = distanceSum / count;
            averageFuelPer100Km = validFuelCount > 0 ? fuelSum / validFuelCount : 0.0;
        }

        static void ShowSummaryReport(
            int[] tripIds,
            double[] distances,
            string[] fuelConsumptions,
            int count)
        {
            if (count == 0)
            {
                System.Console.WriteLine("Сховище порожнє. Немає даних для підрахунку підсумків.");
                return;
            }

            CalculateSinglePassSummary(
                tripIds,
                distances,
                fuelConsumptions,
                count,
                out int totalRecords,
                out double averageFuelPer100Km,
                out double maxDistance,
                out int maxDistanceTripId,
                out double minDistance,
                out int minDistanceTripId,
                out double averageDistance);

            System.Console.WriteLine("=== ПІДСУМКИ ПО РЕЙСАХ ===");
            System.Console.WriteLine($"Кількість записів: {totalRecords}");
            System.Console.WriteLine($"Середня витрата пального на 100 км: {averageFuelPer100Km:F2} л/100 км");
            System.Console.WriteLine($"Найбільша відстань: {maxDistance:F1} км (рейс №{maxDistanceTripId})");
            System.Console.WriteLine($"Найменша відстань: {minDistance:F1} км (рейс №{minDistanceTripId})");
            System.Console.WriteLine($"Середня відстань рейсу: {averageDistance:F2} км");
        }

        static int FindIndexByTripId(int[] tripIds, int count, int targetId)
        {
            for (int i = 0; i < count; i++)
            {
                if (tripIds[i] == targetId)
                {
                    return i;
                }
            }

            return -1;
        }

        static void EditTripRecord(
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
                System.Console.WriteLine("Сховище порожнє. Немає записів для редагування.");
                return;
            }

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

            System.Console.WriteLine();
            int targetId = ReadInt("Введіть номер рейсу для редагування: ", 1, 1000000);
            int index = FindIndexByTripId(tripIds, count, targetId);

            if (index < 0)
            {
                System.Console.WriteLine($"Рейс із номером {targetId} не знайдено.");
                return;
            }

            System.Console.WriteLine($"Редагування рейсу №{tripIds[index]} (порожній Enter залишає поточне значення):");

            drivers[index] = ReadOptionalString($"Водій [{drivers[index]}]: ", drivers[index], 2);
            vehicles[index] = ReadOptionalString($"Автомобіль [{vehicles[index]}]: ", vehicles[index], 2);
            origins[index] = ReadOptionalString($"Пункт відправлення [{origins[index]}]: ", origins[index], 2);
            destinationIds[index] = ReadOptionalInt($"Код пункту призначення [{destinationIds[index]}]: ", destinationIds[index], 1, 100000);

            string currentDateStr = tripDates[index].ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);
            tripDates[index] = ReadOptionalDate($"Дата рейсу [{currentDateStr}] (dd.MM.yyyy): ", tripDates[index]);
            distances[index] = ReadOptionalDouble($"Відстань, км [{distances[index]:F1}]: ", distances[index], 0.1, 20000.0);
            cargoWeights[index] = ReadOptionalDouble($"Вага вантажу, т [{cargoWeights[index]:F1}]: ", cargoWeights[index], 0.0, 5000.0);
            fuelConsumptions[index] = ReadOptionalFuelConsumption($"Витрата пального [{fuelConsumptions[index]}]: ", fuelConsumptions[index]);

            System.Console.WriteLine($"Рейс №{tripIds[index]} успішно оновлено.");
        }

        static void DeleteTripRecord(
            int[] tripIds,
            string[] drivers,
            string[] vehicles,
            string[] origins,
            int[] destinationIds,
            System.DateTime[] tripDates,
            double[] distances,
            double[] cargoWeights,
            string[] fuelConsumptions,
            ref int count)
        {
            if (count == 0)
            {
                System.Console.WriteLine("Сховище порожнє. Немає записів для видалення.");
                return;
            }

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

            System.Console.WriteLine();
            int targetId = ReadInt("Введіть номер рейсу для видалення: ", 1, 1000000);
            int index = FindIndexByTripId(tripIds, count, targetId);

            if (index < 0)
            {
                System.Console.WriteLine($"Рейс із номером {targetId} не знайдено.");
                return;
            }

            System.Console.WriteLine($"Вибрано рейс №{tripIds[index]}: {drivers[index]}, {vehicles[index]}, {origins[index]}.");
            bool confirmed = ReadYesNo("Підтвердити видалення? (так/ні): ");

            if (!confirmed)
            {
                System.Console.WriteLine("Видалення скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                tripIds[i] = tripIds[i + 1];
                drivers[i] = drivers[i + 1];
                vehicles[i] = vehicles[i + 1];
                origins[i] = origins[i + 1];
                destinationIds[i] = destinationIds[i + 1];
                tripDates[i] = tripDates[i + 1];
                distances[i] = distances[i + 1];
                cargoWeights[i] = cargoWeights[i + 1];
                fuelConsumptions[i] = fuelConsumptions[i + 1];
            }

            tripIds[count - 1] = 0;
            drivers[count - 1] = string.Empty;
            vehicles[count - 1] = string.Empty;
            origins[count - 1] = string.Empty;
            destinationIds[count - 1] = 0;
            tripDates[count - 1] = default;
            distances[count - 1] = 0.0;
            cargoWeights[count - 1] = 0.0;
            fuelConsumptions[count - 1] = string.Empty;

            count--;
            System.Console.WriteLine($"Рейс №{targetId} видалено. Залишилось записів: {count}.");
        }

        static void SearchTripsMenu(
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
                System.Console.WriteLine("Сховище порожнє. Шукати нічого.");
                return;
            }

            System.Console.WriteLine("Оберіть спосіб пошуку:");
            System.Console.WriteLine("1 — За частиною текстового поля (водій, авто або пункт відправлення)");
            System.Console.WriteLine("2 — За діапазоном числового поля (відстань або вага вантажу)");
            int mode = ReadInt("Ваш вибір: ", 1, 2);
            System.Console.WriteLine();

            if (mode == 1)
            {
                string query = ReadNonEmptyString("Введіть текст для пошуку: ", 1);
                SearchByText(
                    tripIds,
                    drivers,
                    vehicles,
                    origins,
                    destinationIds,
                    tripDates,
                    distances,
                    cargoWeights,
                    fuelConsumptions,
                    count,
                    query);
            }
            else
            {
                System.Console.WriteLine("Оберіть числове поле:");
                System.Console.WriteLine("1 — Відстань (км)");
                System.Console.WriteLine("2 — Вага вантажу (т)");
                int fieldChoice = ReadInt("Ваш вибір: ", 1, 2);

                double minVal = ReadDouble("Введіть нижню межу (від): ", 0.0, 100000.0);
                double maxVal = ReadDouble("Введіть верхню межу (до): ", 0.0, 100000.0);

                if (minVal > maxVal)
                {
                    System.Console.WriteLine("Помилка: нижня межа не може бути більшою за верхню.");
                    return;
                }

                double[] targetField = fieldChoice == 1 ? distances : cargoWeights;
                SearchByRange(
                    tripIds,
                    drivers,
                    vehicles,
                    origins,
                    destinationIds,
                    tripDates,
                    distances,
                    cargoWeights,
                    fuelConsumptions,
                    targetField,
                    count,
                    minVal,
                    maxVal);
            }
        }

        static void SearchByText(
            int[] tripIds,
            string[] drivers,
            string[] vehicles,
            string[] origins,
            int[] destinationIds,
            System.DateTime[] tripDates,
            double[] distances,
            double[] cargoWeights,
            string[] fuelConsumptions,
            int count,
            string query)
        {
            string normalizedQuery = query.Trim().ToLowerInvariant();
            int foundCount = 0;

            for (int i = 0; i < count; i++)
            {
                bool matchDriver = drivers[i].ToLowerInvariant().Contains(normalizedQuery);
                bool matchVehicle = vehicles[i].ToLowerInvariant().Contains(normalizedQuery);
                bool matchOrigin = origins[i].ToLowerInvariant().Contains(normalizedQuery);

                if (matchDriver || matchVehicle || matchOrigin)
                {
                    if (foundCount == 0)
                    {
                        PrintTableHeader();
                    }

                    PrintTripRow(
                        tripIds[i],
                        drivers[i],
                        vehicles[i],
                        origins[i],
                        destinationIds[i],
                        tripDates[i],
                        distances[i],
                        cargoWeights[i],
                        fuelConsumptions[i]);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                System.Console.WriteLine($"За запитом «{query.Trim()}» нічого не знайдено.");
                return;
            }

            System.Console.WriteLine(new string('-', 99));
            System.Console.WriteLine($"Знайдено записів: {foundCount}.");
        }

        static void SearchByRange(
            int[] tripIds,
            string[] drivers,
            string[] vehicles,
            string[] origins,
            int[] destinationIds,
            System.DateTime[] tripDates,
            double[] distances,
            double[] cargoWeights,
            string[] fuelConsumptions,
            double[] targetField,
            int count,
            double minVal,
            double maxVal)
        {
            int foundCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (targetField[i] >= minVal && targetField[i] <= maxVal)
                {
                    if (foundCount == 0)
                    {
                        PrintTableHeader();
                    }

                    PrintTripRow(
                        tripIds[i],
                        drivers[i],
                        vehicles[i],
                        origins[i],
                        destinationIds[i],
                        tripDates[i],
                        distances[i],
                        cargoWeights[i],
                        fuelConsumptions[i]);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                System.Console.WriteLine($"У діапазоні від {minVal:F1} до {maxVal:F1} нічого не знайдено.");
                return;
            }

            System.Console.WriteLine(new string('-', 99));
            System.Console.WriteLine($"Знайдено записів: {foundCount}.");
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
                if (TryParseFuelValue(fuelConsumptions[i], out double value))
                {
                    totalFuel += value;
                    validCount++;
                }
            }

            return validCount > 0 ? totalFuel / validCount : 0.0;
        }

        static bool TryParseFuelValue(string rawFuel, out double value)
        {
            value = 0.0;
            if (rawFuel is null)
            {
                return false;
            }

            string normalized = rawFuel.Trim().Replace(',', '.');
            return double.TryParse(
                normalized,
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out value) &&
                !double.IsNaN(value) &&
                !double.IsInfinity(value);
        }

        static void PrintTableHeader()
        {
            System.Console.WriteLine($"{"№",4} | {"Водій",-16} | {"Авто",-14} | {"Відправлення",-14} | {"Пункт",5} | {"Дата",10} | {"Км",7} | {"Тонн",6} | {"Витрата",9}");
            System.Console.WriteLine(new string('-', 99));
        }

        static void PrintTripRow(
            int tripId,
            string driver,
            string vehicle,
            string origin,
            int destinationId,
            System.DateTime tripDate,
            double distance,
            double cargoWeight,
            string fuelConsumption)
        {
            string dateStr = tripDate.ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);
            System.Console.WriteLine($"{tripId,4} | {driver,-16} | {vehicle,-14} | {origin,-14} | {destinationId,5} | {dateStr,10} | {distance,7:F1} | {cargoWeight,6:F1} | {fuelConsumption,9}");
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

            PrintTableHeader();

            for (int i = 0; i < count; i++)
            {
                PrintTripRow(
                    tripIds[i],
                    drivers[i],
                    vehicles[i],
                    origins[i],
                    destinationIds[i],
                    tripDates[i],
                    distances[i],
                    cargoWeights[i],
                    fuelConsumptions[i]);
            }

            System.Console.WriteLine(new string('-', 99));
            double avgFuel = CalculateAverageFuelPer100Km(fuelConsumptions, count);
            System.Console.WriteLine($"Усього записів: {count}. Середня витрата пального на 100 км по автопарку: {avgFuel:F2} л/100 км");
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();
                string value = raw is null ? string.Empty : raw.Trim().ToLowerInvariant();

                if (value == "так")
                {
                    return true;
                }

                if (value == "ні")
                {
                    return false;
                }

                System.Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static string ReadOptionalString(string prompt, string currentValue, int minLength)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();

                if (string.IsNullOrEmpty(raw))
                {
                    return currentValue;
                }

                string value = raw.Trim();
                if (value.Length < minLength)
                {
                    System.Console.WriteLine($"Помилка: значення має містити щонайменше {minLength} символи.");
                    continue;
                }

                return value;
            }
        }

        static int ReadOptionalInt(string prompt, int currentValue, int min, int max)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();

                if (string.IsNullOrEmpty(raw))
                {
                    return currentValue;
                }

                if (!int.TryParse(raw.Trim(), out int value))
                {
                    System.Console.WriteLine("Помилка: введіть ціле число або натисніть Enter.");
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

        static double ReadOptionalDouble(string prompt, double currentValue, double min, double max)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();

                if (string.IsNullOrEmpty(raw))
                {
                    return currentValue;
                }

                string normalized = raw.Trim().Replace(',', '.');
                if (!double.TryParse(
                    normalized,
                    System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double value) ||
                    double.IsNaN(value) ||
                    double.IsInfinity(value))
                {
                    System.Console.WriteLine("Помилка: введіть коректне число або натисніть Enter.");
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

        static System.DateTime ReadOptionalDate(string prompt, System.DateTime currentValue)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();

                if (string.IsNullOrEmpty(raw))
                {
                    return currentValue;
                }

                string value = raw.Trim();
                if (!System.DateTime.TryParseExact(
                    value,
                    "dd.MM.yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out System.DateTime parsedDate))
                {
                    System.Console.WriteLine("Помилка: введіть коректну дату у форматі dd.MM.yyyy або натисніть Enter.");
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

        static string ReadOptionalFuelConsumption(string prompt, string currentValue)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();

                if (string.IsNullOrEmpty(raw))
                {
                    return currentValue;
                }

                string normalized = raw.Trim().Replace(',', '.');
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
                    System.Console.WriteLine("Помилка: введіть додатне число витрати пального (до 200) або натисніть Enter.");
                    continue;
                }

                return parsedFuel.ToString("F1", System.Globalization.CultureInfo.InvariantCulture);
            }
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