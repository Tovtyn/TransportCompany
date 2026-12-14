namespace TransportCompany
{
    internal class Program
    {
        const char CsvSeparator = ';';

        static void Main()
        {
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;
            System.Console.InputEncoding = System.Text.Encoding.UTF8;

            string tripsPath = PathTo("trips.txt");
            string destsPath = PathTo("destinations.txt");
            string usersPath = PathTo("users.txt");
            string csvPath = PathTo("trips.csv");

            System.Console.WriteLine("Шляхи до файлів даних:");
            System.Console.WriteLine($"  Рейси:       {tripsPath}");
            System.Console.WriteLine($"  Довідник:    {destsPath}");
            System.Console.WriteLine($"  Користувачі: {usersPath}");
            System.Console.WriteLine($"  CSV:         {csvPath}");
            System.Console.WriteLine();

            const int capacity = 100;
            const int userCapacity = 50;

            int[] userIds = new int[userCapacity];
            string[] userLogins = new string[userCapacity];
            byte[][] userPasswordHashes = new byte[userCapacity][];
            string[] userRoles = new string[userCapacity];
            int userCount = 0;
            int nextUserId = 1;

            EnsureInitialAdmin(userIds, userLogins, userPasswordHashes, userRoles, ref userCount, ref nextUserId);

            int[] destIds = new int[capacity];
            string[] destNames = new string[capacity];
            bool[] destActive = new bool[capacity];
            int destCount = 0;
            int nextDestId = 101;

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
            bool hasUnsavedChanges = false;

            LoadAllOnStartup(
                destsPath, tripsPath, usersPath,
                destIds, destNames, destActive, ref destCount, ref nextDestId,
                tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, ref count, ref nextId,
                userIds, userLogins, userPasswordHashes, userRoles, ref userCount, ref nextUserId,
                capacity, userCapacity);

            System.Console.Write("Натисніть Enter для входу...");
            System.Console.ReadLine();

            int currentUserIndex = -1;
            bool running = true;

            while (running)
            {
                if (currentUserIndex < 0)
                {
                    currentUserIndex = AuthPrompt(
                        userIds, userLogins, userPasswordHashes, userRoles,
                        ref userCount, ref nextUserId, userCapacity, ref running, ref hasUnsavedChanges,
                        destsPath, tripsPath, usersPath,
                        destIds, destNames, destActive, destCount,
                        tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, count);
                    continue;
                }

                string currentRole = userRoles[currentUserIndex];
                ShowMenu(currentRole, userLogins[currentUserIndex]);
                string choice = Normalize(System.Console.ReadLine());
                System.Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintTripsTable(tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, count, destIds, destNames, destCount);
                        Pause();
                        break;

                    case "2":
                        if (RequireAdmin(currentRole, "додавати рейси"))
                        {
                            AddTripRecord(tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, ref count, ref nextId, capacity, destIds, destNames, destActive, destCount, ref hasUnsavedChanges);
                        }
                        Pause();
                        break;

                    case "3":
                        SearchTripsMenu(tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, count, destIds, destNames, destCount);
                        Pause();
                        break;

                    case "4":
                        if (RequireAdmin(currentRole, "редагувати рейси"))
                        {
                            EditTripRecord(tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, count, destIds, destNames, destActive, destCount, ref hasUnsavedChanges);
                        }
                        Pause();
                        break;

                    case "5":
                        if (RequireAdmin(currentRole, "видаляти рейси"))
                        {
                            DeleteTripRecord(tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, ref count, destIds, destNames, destCount, ref hasUnsavedChanges);
                        }
                        Pause();
                        break;

                    case "6":
                        RunPivotTableMenu(destinationIds, tripDates, distances, count, destIds, destNames, destCount);
                        Pause();
                        break;

                    case "7":
                        SaveAllToFiles(
                            destsPath, tripsPath, usersPath,
                            destIds, destNames, destActive, destCount,
                            tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, count,
                            userIds, userLogins, userPasswordHashes, userRoles, userCount);
                        hasUnsavedChanges = false;
                        Pause();
                        break;

                    case "8":
                        LoadAllFromFiles(
                            destsPath, tripsPath, usersPath,
                            destIds, destNames, destActive, ref destCount, ref nextDestId,
                            tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, ref count, ref nextId,
                            userIds, userLogins, userPasswordHashes, userRoles, ref userCount, ref nextUserId,
                            capacity, userCapacity);
                        hasUnsavedChanges = false;
                        Pause();
                        break;

                    case "9":
                        static void RunCsvMenu(
            string defaultPath, int[] tripIds, string[] drivers, string[] vehicles, string[] origins,
            int[] destinationIds, System.DateTime[] tripDates, double[] distances, double[] cargoWeights,
            string[] fuelConsumptions, ref int count, ref int nextId, int capacity,
            int[] destIds, string[] destNames, int destCount, ref bool hasUnsavedChanges)
        {
            System.Console.WriteLine("1 — Експорт у CSV | 2 — Імпорт із CSV");
            int action = ReadInt("Ваш вибір: ", 1, 2);
            System.Console.Write($"Шлях до CSV [{defaultPath}]: ");
            string? rawPath = System.Console.ReadLine();
            string path = string.IsNullOrWhiteSpace(rawPath) ? defaultPath : rawPath.Trim();
            System.Console.WriteLine();

            if (action == 1)
            {
                ExportTripsToCsv(path, tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, count);
                return;
            }

            System.Console.WriteLine("Режим імпорту: 1 — Додати до наявних | 2 — Замінити все сховище");
            bool replaceAll = ReadInt("Ваш вибір: ", 1, 2) == 2;
            System.Console.WriteLine();

            ImportTripsFromCsv(
                path, replaceAll, tripIds, drivers, vehicles, origins, destinationIds,
                tripDates, distances, cargoWeights, fuelConsumptions,
                ref count, ref nextId, capacity, destIds, destNames, destCount, ref hasUnsavedChanges);
        }

        static void ImportTripsFromCsv(
            string path, bool replaceAll, int[] tripIds, string[] drivers, string[] vehicles, string[] origins,
            int[] destinationIds, System.DateTime[] tripDates, double[] distances, double[] cargoWeights,
            string[] fuelConsumptions, ref int count, ref int nextId, int capacity,
            int[] destIds, string[] destNames, int destCount, ref bool hasUnsavedChanges)
        {
            if (!System.IO.File.Exists(path))
            {
                System.Console.WriteLine($"Помилка: файл не знайдено ({path}).");
                return;
            }

            string[] lines = System.IO.File.ReadAllLines(path, System.Text.Encoding.UTF8);
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var rejected = new System.Collections.Generic.List<string>();

            int targetCount = replaceAll ? 0 : count;
            int maxId = replaceAll ? 0 : nextId - 1;
            int[] tIds = new int[capacity];
            string[] tDrivers = new string[capacity];
            string[] tVehicles = new string[capacity];
            string[] tOrigins = new string[capacity];
            int[] tDestIds = new int[capacity];
            System.DateTime[] tDates = new System.DateTime[capacity];
            double[] tDist = new double[capacity];
            double[] tWeight = new double[capacity];
            string[] tFuel = new string[capacity];

            if (!replaceAll)
            {
                for (int i = 0; i < count; i++)
                {
                    tIds[i] = tripIds[i];
                    tDrivers[i] = drivers[i];
                    tVehicles[i] = vehicles[i];
                    tOrigins[i] = origins[i];
                    tDestIds[i] = destinationIds[i];
                    tDates[i] = tripDates[i];
                    tDist[i] = distances[i];
                    tWeight[i] = cargoWeights[i];
                    tFuel[i] = fuelConsumptions[i];
                }
            }

            int readCount = 0;
            int acceptedCount = 0;
            int overflowCount = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                string raw = lines[i];
                if (string.IsNullOrWhiteSpace(raw))
                {
                    continue;
                }

                if (i == 0 && raw.TrimStart().StartsWith("Id" + CsvSeparator, System.StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                readCount++;
                string[]? parts = ParseCsvLine(raw);

                if (parts is null)
                {
                    rejected.Add($"Рядок {i + 1}: порушено формат лапок CSV.");
                    continue;
                }

                if (parts.Length != 9)
                {
                    rejected.Add($"Рядок {i + 1}: очікувалось 9 полів, отримано {parts.Length}.");
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int id) || id <= 0)
                {
                    rejected.Add($"Рядок {i + 1}: некоректний Id.");
                    continue;
                }

                string driver = Normalize(parts[1]);
                string vehicle = Normalize(parts[2]);
                string origin = Normalize(parts[3]);
                if (!IsValidText(driver, 1) || !IsValidText(vehicle, 3) || !IsValidText(origin, 2))
                {
                    rejected.Add($"Рядок {i + 1}: некоректні текстові поля.");
                    continue;
                }

                if (!int.TryParse(parts[4].Trim(), out int destId) || FindIndexById(destIds, destCount, destId) < 0)
                {
                    rejected.Add($"Рядок {i + 1}: невідомий код пункту призначення ({parts[4].Trim()}).");
                    continue;
                }

                if (!System.DateTime.TryParseExact(parts[5].Trim(), "dd.MM.yyyy", inv, System.Globalization.DateTimeStyles.None, out System.DateTime date) || date.Date > System.DateTime.Today)
                {
                    rejected.Add($"Рядок {i + 1}: некоректна дата ({parts[5].Trim()}).");
                    continue;
                }

                if (!double.TryParse(parts[6].Trim(), System.Globalization.NumberStyles.Float, inv, out double dist) || dist < 0.1 || dist > 20000.0)
                {
                    rejected.Add($"Рядок {i + 1}: некоректна відстань ({parts[6].Trim()}).");
                    continue;
                }

                if (!double.TryParse(parts[7].Trim(), System.Globalization.NumberStyles.Float, inv, out double weight) || weight < 0.0 || weight > 5000.0)
                {
                    rejected.Add($"Рядок {i + 1}: некоректна вага ({parts[7].Trim()}).");
                    continue;
                }

                if (!TryParseFuel(parts[8].Trim(), out double fuelVal))
                {
                    rejected.Add($"Рядок {i + 1}: некоректна витрата пального ({parts[8].Trim()}).");
                    continue;
                }

                if (targetCount >= capacity)
                {
                    overflowCount++;
                    continue;
                }

                int assignedId = FindIndexById(tIds, targetCount, id) >= 0 ? ++maxId : id;
                if (assignedId > maxId)
                {
                    maxId = assignedId;
                }

                int idx = targetCount++;
                tIds[idx] = assignedId;
                tDrivers[idx] = driver;
                tVehicles[idx] = vehicle;
                tOrigins[idx] = origin;
                tDestIds[idx] = destId;
                tDates[idx] = date;
                tDist[idx] = dist;
                tWeight[idx] = weight;
                tFuel[idx] = fuelVal.ToString("F1", inv);
                acceptedCount++;
            }

            if (acceptedCount > 0 || replaceAll)
            {
                count = targetCount;
                for (int i = 0; i < count; i++)
                {
                    tripIds[i] = tIds[i];
                    drivers[i] = tDrivers[i];
                    vehicles[i] = tVehicles[i];
                    origins[i] = tOrigins[i];
                    destinationIds[i] = tDestIds[i];
                    tripDates[i] = tDates[i];
                    distances[i] = tDist[i];
                    cargoWeights[i] = tWeight[i];
                    fuelConsumptions[i] = tFuel[i];
                }
                nextId = maxId + 1;
                hasUnsavedChanges = true;
            }

            System.Console.WriteLine("=== ЗВІТ ПРО ІМПОРТ CSV ===");
            System.Console.WriteLine($"Прочитано рядків даних: {readCount}");
            System.Console.WriteLine($"Прийнято:              {acceptedCount}");
            System.Console.WriteLine($"Відкинуто:             {rejected.Count}");

            if (overflowCount > 0)
            {
                System.Console.WriteLine($"Поза межами сховища (ліміт {capacity}): {overflowCount} рядків не завантажено.");
            }

            if (rejected.Count > 0)
            {
                System.Console.WriteLine("Перелік відкинутих рядків:");
                for (int i = 0; i < rejected.Count; i++)
                {
                    System.Console.WriteLine("  - " + rejected[i]);
                }
            }
        }
                        Pause();
                        break;

                    case "10":
                        if (RequireAdmin(currentRole, "керувати довідником"))
                        {
                            ManageDestinationsMenu(destIds, destNames, destActive, ref destCount, ref nextDestId, capacity, ref hasUnsavedChanges);
                        }
                        Pause();
                        break;

                    case "11":
                        if (RequireAdmin(currentRole, "переглядати підсумки"))
                        {
                            ShowSummaryReport(tripIds, distances, fuelConsumptions, count);
                        }
                        Pause();
                        break;

                    case "12":
                        if (RequireAdmin(currentRole, "заповнювати тестовими даними"))
                        {
                            SeedSampleData(tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, ref count, ref nextId, capacity, destIds, destNames, destActive, ref destCount, ref nextDestId, ref hasUnsavedChanges);
                        }
                        Pause();
                        break;

                    case "13":
                        if (RequireAdmin(currentRole, "переглядати довідку"))
                        {
                            ShowAbout();
                        }
                        Pause();
                        break;

                    case "14":
                        RunCodeResearch();
                        Pause();
                        break;

                    case "15":
                        ChangePassword(userLogins, userPasswordHashes, currentUserIndex, ref hasUnsavedChanges);
                        Pause();
                        break;

                    case "16":
                        currentUserIndex = -1;
                        System.Console.WriteLine("Виконано вихід із сеансу.");
                        Pause();
                        break;

                    case "0":
                        if (hasUnsavedChanges && ReadYesNo("Є незбережені зміни. Зберегти перед виходом? (так/ні): "))
                        {
                            SaveAllToFiles(
                                destsPath, tripsPath, usersPath,
                                destIds, destNames, destActive, destCount,
                                tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, count,
                                userIds, userLogins, userPasswordHashes, userRoles, userCount);
                        }
                        hasUnsavedChanges = false;
                        running = false;
                        System.Console.WriteLine("Роботу завершено.");
                        break;

                    default:
                        System.Console.WriteLine("Помилка: оберіть коректний пункт меню.");
                        Pause();
                        break;
                }
            }
        }

        static string Escape(string? value)
        {
            string s = value ?? string.Empty;
            bool needsQuotes = s.IndexOf(CsvSeparator) >= 0 || s.IndexOf('"') >= 0 || s.IndexOf('\n') >= 0 || s.IndexOf('\r') >= 0;
            if (!needsQuotes)
            {
                return s;
            }
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }

        static string[]? ParseCsvLine(string line)
        {
            var fields = new System.Collections.Generic.List<string>();
            var sb = new System.Text.StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];
                if (inQuotes)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            sb.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        sb.Append(ch);
                    }
                }
                else
                {
                    if (ch == '"')
                    {
                        if (sb.Length > 0)
                        {
                            return null;
                        }
                        inQuotes = true;
                    }
                    else if (ch == CsvSeparator)
                    {
                        fields.Add(sb.ToString());
                        sb.Clear();
                    }
                    else
                    {
                        sb.Append(ch);
                    }
                }
            }

            if (inQuotes)
            {
                return null;
            }

            fields.Add(sb.ToString());
            return fields.ToArray();
        }

        static void RunCsvMenu(
            string defaultPath, int[] tripIds, string[] drivers, string[] vehicles, string[] origins,
            int[] destinationIds, System.DateTime[] tripDates, double[] distances, double[] cargoWeights,
            string[] fuelConsumptions, ref int count, ref int nextId, int capacity,
            int[] destIds, string[] destNames, int destCount, ref bool hasUnsavedChanges)
        {
            System.Console.WriteLine("1 — Експорт у CSV | 2 — Імпорт із CSV");
            int action = ReadInt("Ваш вибір: ", 1, 2);
            System.Console.Write($"Шлях до CSV [{defaultPath}]: ");
            string? rawPath = System.Console.ReadLine();
            string path = string.IsNullOrWhiteSpace(rawPath) ? defaultPath : rawPath.Trim();
            System.Console.WriteLine();

            if (action == 1)
            {
                ExportTripsToCsv(path, tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, count);
            }
            else
            {
                ImportTripsFromCsv(
                    path, tripIds, drivers, vehicles, origins, destinationIds,
                    tripDates, distances, cargoWeights, fuelConsumptions,
                    ref count, ref nextId, capacity, destIds, destNames, destCount, ref hasUnsavedChanges);
            }
        }

        static void ExportTripsToCsv(
            string path, int[] tripIds, string[] drivers, string[] vehicles, string[] origins,
            int[] destinationIds, System.DateTime[] tripDates, double[] distances, double[] cargoWeights,
            string[] fuelConsumptions, int count)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            string header = string.Join(CsvSeparator, "Id", "Driver", "Vehicle", "Origin", "DestinationId", "Date", "Distance", "CargoWeight", "FuelConsumption");
            string[] lines = new string[count + 1];
            lines[0] = header;

            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(CsvSeparator,
                    tripIds[i],
                    Escape(drivers[i]),
                    Escape(vehicles[i]),
                    Escape(origins[i]),
                    destinationIds[i],
                    tripDates[i].ToString("dd.MM.yyyy", inv),
                    distances[i].ToString("0.##", inv),
                    cargoWeights[i].ToString("0.##", inv),
                    Escape(fuelConsumptions[i]));
            }

            System.IO.File.WriteAllLines(path, lines, System.Text.Encoding.UTF8);
            System.Console.WriteLine($"Експортовано записів: {count} -> {path}");
        }

        static void ImportTripsFromCsv(
            string path, int[] tripIds, string[] drivers, string[] vehicles, string[] origins,
            int[] destinationIds, System.DateTime[] tripDates, double[] distances, double[] cargoWeights,
            string[] fuelConsumptions, ref int count, ref int nextId, int capacity,
            int[] destIds, string[] destNames, int destCount, ref bool hasUnsavedChanges)
        {
            if (!System.IO.File.Exists(path))
            {
                System.Console.WriteLine($"Помилка: файл не знайдено ({path}).");
                return;
            }

            string[] lines = System.IO.File.ReadAllLines(path, System.Text.Encoding.UTF8);
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var rejected = new System.Collections.Generic.List<string>();

            int readCount = 0;
            int acceptedCount = 0;
            int maxId = nextId - 1;

            for (int i = 0; i < lines.Length; i++)
            {
                string raw = lines[i];
                if (string.IsNullOrWhiteSpace(raw))
                {
                    continue;
                }

                if (i == 0 && raw.TrimStart().StartsWith("Id" + CsvSeparator, System.StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                readCount++;

                if (count >= capacity)
                {
                    rejected.Add($"Рядок {i + 1}: переповнення сховища (ліміт {capacity}).");
                    continue;
                }

                string[]? parts = ParseCsvLine(raw);
                if (parts is null)
                {
                    rejected.Add($"Рядок {i + 1}: порушено формат лапок CSV.");
                    continue;
                }

                if (parts.Length != 9)
                {
                    rejected.Add($"Рядок {i + 1}: очікувалось 9 полів, отримано {parts.Length}.");
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int id) || id <= 0)
                {
                    rejected.Add($"Рядок {i + 1}: некоректний Id.");
                    continue;
                }

                string driver = Normalize(parts[1]);
                string vehicle = Normalize(parts[2]);
                string origin = Normalize(parts[3]);
                if (!IsValidText(driver, 1) || !IsValidText(vehicle, 3) || !IsValidText(origin, 2))
                {
                    rejected.Add($"Рядок {i + 1}: некоректні текстові поля.");
                    continue;
                }

                if (!int.TryParse(parts[4].Trim(), out int destId) || FindIndexById(destIds, destCount, destId) < 0)
                {
                    rejected.Add($"Рядок {i + 1}: невідомий код пункту призначення ({parts[4].Trim()}).");
                    continue;
                }

                if (!System.DateTime.TryParseExact(parts[5].Trim(), "dd.MM.yyyy", inv, System.Globalization.DateTimeStyles.None, out System.DateTime date) || date.Date > System.DateTime.Today)
                {
                    rejected.Add($"Рядок {i + 1}: некоректна дата ({parts[5].Trim()}).");
                    continue;
                }

                if (!double.TryParse(parts[6].Trim(), System.Globalization.NumberStyles.Float, inv, out double dist) || dist < 0.1 || dist > 20000.0)
                {
                    rejected.Add($"Рядок {i + 1}: некоректна відстань ({parts[6].Trim()}).");
                    continue;
                }

                if (!double.TryParse(parts[7].Trim(), System.Globalization.NumberStyles.Float, inv, out double weight) || weight < 0.0 || weight > 5000.0)
                {
                    rejected.Add($"Рядок {i + 1}: некоректна вага ({parts[7].Trim()}).");
                    continue;
                }

                if (!TryParseFuel(parts[8].Trim(), out double fuelVal))
                {
                    rejected.Add($"Рядок {i + 1}: некоректна витрата пального ({parts[8].Trim()}).");
                    continue;
                }

                int assignedId = FindIndexById(tripIds, count, id) >= 0 ? ++maxId : id;
                if (assignedId > maxId)
                {
                    maxId = assignedId;
                }

                int idx = count++;
                tripIds[idx] = assignedId;
                drivers[idx] = driver;
                vehicles[idx] = vehicle;
                origins[idx] = origin;
                destinationIds[idx] = destId;
                tripDates[idx] = date;
                distances[idx] = dist;
                cargoWeights[idx] = weight;
                fuelConsumptions[idx] = fuelVal.ToString("F1", inv);
                acceptedCount++;
            }

            if (acceptedCount > 0)
            {
                nextId = maxId + 1;
                hasUnsavedChanges = true;
            }

            System.Console.WriteLine("=== ЗВІТ ПРО ІМПОРТ CSV ===");
            System.Console.WriteLine($"Прочитано рядків даних: {readCount}");
            System.Console.WriteLine($"Прийнято:              {acceptedCount}");
            System.Console.WriteLine($"Відкинуто:             {rejected.Count}");

            if (rejected.Count > 0)
            {
                System.Console.WriteLine("Перелік відкинутих рядків:");
                for (int i = 0; i < rejected.Count; i++)
                {
                    System.Console.WriteLine("  - " + rejected[i]);
                }
            }
        }

        static string PathTo(string fileName)
        {
            return System.IO.Path.Combine(System.AppContext.BaseDirectory, fileName);
        }

        static void LoadAllOnStartup(
            string destsPath, string tripsPath, string usersPath,
            int[] destIds, string[] destNames, bool[] destActive, ref int destCount, ref int nextDestId,
            int[] tripIds, string[] drivers, string[] vehicles, string[] origins, int[] destinationIds, System.DateTime[] tripDates, double[] distances, double[] cargoWeights, string[] fuelConsumptions, ref int count, ref int nextId,
            int[] userIds, string[] userLogins, byte[][] userHashes, string[] userRoles, ref int userCount, ref int nextUserId,
            int capacity, int userCapacity)
        {
            if (!System.IO.File.Exists(destsPath) && !System.IO.File.Exists(tripsPath) && !System.IO.File.Exists(usersPath))
            {
                System.Console.WriteLine("Файлів даних ще немає — запускаємо з початковим станом.");
                return;
            }

            LoadAllFromFiles(
                destsPath, tripsPath, usersPath,
                destIds, destNames, destActive, ref destCount, ref nextDestId,
                tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, ref count, ref nextId,
                userIds, userLogins, userHashes, userRoles, ref userCount, ref nextUserId,
                capacity, userCapacity);
        }

        static void SaveAllToFiles(
            string destsPath, string tripsPath, string usersPath,
            int[] destIds, string[] destNames, bool[] destActive, int destCount,
            int[] tripIds, string[] drivers, string[] vehicles, string[] origins, int[] destinationIds, System.DateTime[] tripDates, double[] distances, double[] cargoWeights, string[] fuelConsumptions, int count,
            int[] userIds, string[] userLogins, byte[][] userHashes, string[] userRoles, int userCount)
        {
            string[] dLines = new string[destCount];
            for (int i = 0; i < destCount; i++)
            {
                dLines[i] = string.Join("|", destIds[i], destNames[i], destActive[i] ? "1" : "0");
            }
            System.IO.File.WriteAllLines(destsPath, dLines, System.Text.Encoding.UTF8);

            SaveTripsToFile(tripsPath, tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, count);

            string[] uLines = new string[userCount];
            for (int i = 0; i < userCount; i++)
            {
                string hashHex = System.Convert.ToHexString(userHashes[i]);
                uLines[i] = string.Join("|", userIds[i], userLogins[i], userRoles[i], hashHex);
            }
            System.IO.File.WriteAllLines(usersPath, uLines, System.Text.Encoding.UTF8);

            System.Console.WriteLine("Усі дані збережено (довідник, рейси, користувачі).");
        }

        static void LoadAllFromFiles(
            string destsPath, string tripsPath, string usersPath,
            int[] destIds, string[] destNames, bool[] destActive, ref int destCount, ref int nextDestId,
            int[] tripIds, string[] drivers, string[] vehicles, string[] origins, int[] destinationIds, System.DateTime[] tripDates, double[] distances, double[] cargoWeights, string[] fuelConsumptions, ref int count, ref int nextId,
            int[] userIds, string[] userLogins, byte[][] userHashes, string[] userRoles, ref int userCount, ref int nextUserId,
            int capacity, int userCapacity)
        {
            if (System.IO.File.Exists(destsPath))
            {
                string[] lines = System.IO.File.ReadAllLines(destsPath, System.Text.Encoding.UTF8);
                destCount = 0;
                int maxId = 100;
                for (int i = 0; i < lines.Length; i++)
                {
                    string l = lines[i].Trim();
                    if (l.Length == 0) continue;
                    if (destCount >= capacity) break;
                    string[] p = l.Split('|');
                    if (p.Length != 3 || !int.TryParse(p[0].Trim(), out int id)) continue;

                    destIds[destCount] = id;
                    destNames[destCount] = Normalize(p[1]);
                    destActive[destCount] = p[2].Trim() == "1" || p[2].Trim().Equals("true", System.StringComparison.OrdinalIgnoreCase);
                    if (id > maxId) maxId = id;
                    destCount++;
                }
                nextDestId = maxId + 1;
                System.Console.WriteLine($"Завантажено пунктів призначення: {destCount}.");
            }
            else
            {
                System.Console.WriteLine($"Файл довідника відсутній: {destsPath}");
            }

            LoadTripsFromFile(tripsPath, tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, ref count, ref nextId, capacity);

            if (System.IO.File.Exists(usersPath))
            {
                string[] lines = System.IO.File.ReadAllLines(usersPath, System.Text.Encoding.UTF8);
                int tempCount = 0;
                int maxId = 0;
                int[] tIds = new int[userCapacity];
                string[] tLogins = new string[userCapacity];
                byte[][] tHashes = new byte[userCapacity][];
                string[] tRoles = new string[userCapacity];

                for (int i = 0; i < lines.Length; i++)
                {
                    string l = lines[i].Trim();
                    if (l.Length == 0) continue;
                    if (tempCount >= userCapacity) break;
                    string[] p = l.Split('|');
                    if (p.Length != 4 || !int.TryParse(p[0].Trim(), out int id)) continue;

                    try
                    {
                        byte[] h = System.Convert.FromHexString(p[3].Trim());
                        if (h.Length != 32) continue;

                        tIds[tempCount] = id;
                        tLogins[tempCount] = Normalize(p[1]);
                        tRoles[tempCount] = Normalize(p[2]);
                        tHashes[tempCount] = h;
                        if (id > maxId) maxId = id;
                        tempCount++;
                    }
                    catch
                    {
                        continue;
                    }
                }

                if (tempCount > 0)
                {
                    userCount = tempCount;
                    nextUserId = maxId + 1;
                    for (int i = 0; i < userCount; i++)
                    {
                        userIds[i] = tIds[i];
                        userLogins[i] = tLogins[i];
                        userRoles[i] = tRoles[i];
                        userHashes[i] = tHashes[i];
                    }
                    System.Console.WriteLine($"Завантажено користувачів: {userCount}.");
                }
            }
            else
            {
                System.Console.WriteLine($"Файл користувачів відсутній: {usersPath}");
            }
        }

        static void SaveTripsToFile(
            string path, int[] tripIds, string[] drivers, string[] vehicles, string[] origins,
            int[] destinationIds, System.DateTime[] tripDates, double[] distances, double[] cargoWeights,
            string[] fuelConsumptions, int count)
        {
            string[] lines = new string[count];
            var inv = System.Globalization.CultureInfo.InvariantCulture;

            for (int i = 0; i < count; i++)
            {
                lines[i] = string.Join("|",
                    tripIds[i],
                    drivers[i],
                    vehicles[i],
                    origins[i],
                    destinationIds[i],
                    tripDates[i].ToString("dd.MM.yyyy", inv),
                    distances[i].ToString("0.##", inv),
                    cargoWeights[i].ToString("0.##", inv),
                    fuelConsumptions[i]);
            }

            System.IO.File.WriteAllLines(path, lines, System.Text.Encoding.UTF8);
            System.Console.WriteLine($"Збережено рейсів: {count} -> {path}");
        }

        static void LoadTripsFromFile(
            string path, int[] tripIds, string[] drivers, string[] vehicles, string[] origins,
            int[] destinationIds, System.DateTime[] tripDates, double[] distances, double[] cargoWeights,
            string[] fuelConsumptions, ref int count, ref int nextId, int capacity)
        {
            if (!System.IO.File.Exists(path))
            {
                System.Console.WriteLine($"Файл не знайдено: {path}");
                return;
            }

            string[] rawLines = System.IO.File.ReadAllLines(path, System.Text.Encoding.UTF8);
            count = 0;
            int maxId = 0;
            var inv = System.Globalization.CultureInfo.InvariantCulture;

            for (int i = 0; i < rawLines.Length; i++)
            {
                string line = rawLines[i].Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                if (count >= capacity)
                {
                    System.Console.WriteLine($"Досягнуто ліміту сховища ({capacity}). Завантаження зупинено.");
                    break;
                }

                string[] parts = line.Split('|');
                if (parts.Length != 9)
                {
                    System.Console.WriteLine($"Рядок {i + 1} пропущено: очікувалось 9 полів.");
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int id) ||
                    !int.TryParse(parts[4].Trim(), out int destId) ||
                    !System.DateTime.TryParseExact(parts[5].Trim(), "dd.MM.yyyy", inv, System.Globalization.DateTimeStyles.None, out System.DateTime date) ||
                    !double.TryParse(parts[6].Trim().Replace(',', '.'), System.Globalization.NumberStyles.Float, inv, out double dist) ||
                    !double.TryParse(parts[7].Trim().Replace(',', '.'), System.Globalization.NumberStyles.Float, inv, out double weight))
                {
                    System.Console.WriteLine($"Рядок {i + 1} пропущено: некоректний формат значень.");
                    continue;
                }

                tripIds[count] = id;
                drivers[count] = Normalize(parts[1]);
                vehicles[count] = Normalize(parts[2]);
                origins[count] = Normalize(parts[3]);
                destinationIds[count] = destId;
                tripDates[count] = date;
                distances[count] = dist;
                cargoWeights[count] = weight;
                fuelConsumptions[count] = Normalize(parts[8]);

                if (id > maxId)
                {
                    maxId = id;
                }

                count++;
            }

            nextId = maxId + 1;
            System.Console.WriteLine($"Завантажено рейсів: {count}.");
        }

        static bool RequireAdmin(string role, string actionName)
        {
            if (role == "адміністратор")
            {
                return true;
            }

            System.Console.WriteLine($"Доступ заборонено: {actionName} може лише адміністратор.");
            return false;
        }

        static void EnsureInitialAdmin(int[] ids, string[] logins, byte[][] hashes, string[] roles, ref int userCount, ref int nextId)
        {
            if (userCount > 0)
            {
                return;
            }

            ids[0] = nextId++;
            logins[0] = "admin";
            hashes[0] = ComputePasswordHash("admin123");
            roles[0] = "адміністратор";
            userCount = 1;
        }

        static byte[] ComputePasswordHash(string password)
        {
            return System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(password));
        }

        static string ReadPassword(string prompt)
        {
            System.Console.Write(prompt);
            var sb = new System.Text.StringBuilder();

            while (true)
            {
                var key = System.Console.ReadKey(intercept: true);
                if (key.Key == System.ConsoleKey.Enter)
                {
                    System.Console.WriteLine();
                    return sb.ToString();
                }

                if (key.Key == System.ConsoleKey.Backspace)
                {
                    if (sb.Length > 0)
                    {
                        sb.Length--;
                    }
                    continue;
                }

                if (!char.IsControl(key.KeyChar))
                {
                    sb.Append(key.KeyChar);
                }
            }
        }

        static int AuthPrompt(
            int[] ids, string[] logins, byte[][] hashes, string[] roles, ref int userCount, ref int nextId, int capacity,
            ref bool running, ref bool hasUnsavedChanges,
            string destsPath, string tripsPath, string usersPath,
            int[] destIds, string[] destNames, bool[] destActive, int destCount,
            int[] tripIds, string[] drivers, string[] vehicles, string[] origins, int[] destinationIds, System.DateTime[] tripDates, double[] distances, double[] cargoWeights, string[] fuelConsumptions, int count)
        {
            System.Console.Clear();
            System.Console.WriteLine("=== ВХІД У СИСТЕМУ «ТРАНСПОРТНА КОМПАНІЯ» ===");
            System.Console.WriteLine("1 — Увійти");
            System.Console.WriteLine("2 — Зареєструватися");
            System.Console.WriteLine("0 — Вихід з програми");
            System.Console.Write("Ваш вибір: ");
            string choice = Normalize(System.Console.ReadLine());
            System.Console.WriteLine();

            if (choice == "1")
            {
                return LoginUser(logins, hashes, userCount);
            }

            if (choice == "2")
            {
                return RegisterUser(ids, logins, hashes, roles, ref userCount, ref nextId, capacity, ref hasUnsavedChanges);
            }

            if (choice == "0")
            {
                if (hasUnsavedChanges && ReadYesNo("Є незбережені зміни. Зберегти перед виходом? (так/ні): "))
                {
                    SaveAllToFiles(
                        destsPath, tripsPath, usersPath,
                        destIds, destNames, destActive, destCount,
                        tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, count,
                        ids, logins, hashes, roles, userCount);
                }
                hasUnsavedChanges = false;
                running = false;
                System.Console.WriteLine("Роботу завершено.");
                return -1;
            }

            System.Console.WriteLine("Помилка: оберіть 1, 2 або 0.");
            Pause();
            return -1;
        }

        static int LoginUser(string[] logins, byte[][] hashes, int userCount)
        {
            System.Console.Write("Логін: ");
            string login = Normalize(System.Console.ReadLine()).ToLowerInvariant();
            string password = ReadPassword("Пароль: ");

            int idx = -1;
            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLowerInvariant() == login)
                {
                    idx = i;
                    break;
                }
            }

            byte[] inputHash = ComputePasswordHash(password);
            if (idx < 0 || hashes[idx] is null || !System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(hashes[idx], inputHash))
            {
                System.Console.WriteLine("Невірний логін або пароль.");
                Pause();
                return -1;
            }

            System.Console.WriteLine($"Вхід виконано. Вітаємо, {logins[idx]}.");
            Pause();
            return idx;
        }

        static int RegisterUser(int[] ids, string[] logins, byte[][] hashes, string[] roles, ref int userCount, ref int nextId, int capacity, ref bool hasUnsavedChanges)
        {
            if (userCount >= capacity)
            {
                System.Console.WriteLine("Досягнуто максимальну кількість користувачів.");
                Pause();
                return -1;
            }

            string login;
            while (true)
            {
                System.Console.Write("Введіть логін (не менше 2 символів): ");
                login = Normalize(System.Console.ReadLine());
                if (login.Length < 2)
                {
                    System.Console.WriteLine("Помилка: логін має містити щонайменше 2 символи.");
                    continue;
                }

                string lower = login.ToLowerInvariant();
                bool exists = false;
                for (int i = 0; i < userCount; i++)
                {
                    if (logins[i].ToLowerInvariant() == lower)
                    {
                        exists = true;
                        break;
                    }
                }

                if (exists)
                {
                    System.Console.WriteLine("Помилка: користувач із таким логіном уже існує.");
                    continue;
                }

                break;
            }

            string password;
            while (true)
            {
                password = ReadPassword("Введіть пароль (не менше 4 символів): ");
                if (password.Length < 4)
                {
                    System.Console.WriteLine("Помилка: пароль має містити щонайменше 4 символи.");
                    continue;
                }
                break;
            }

            int idx = userCount++;
            ids[idx] = nextId++;
            logins[idx] = login;
            hashes[idx] = ComputePasswordHash(password);
            roles[idx] = "користувач";
            hasUnsavedChanges = true;

            System.Console.WriteLine($"Реєстрацію завершено. Призначена роль: {roles[idx]}.");
            Pause();
            return idx;
        }

        static void ChangePassword(string[] logins, byte[][] hashes, int currentIndex, ref bool hasUnsavedChanges)
        {
            if (currentIndex < 0 || hashes[currentIndex] is null)
            {
                return;
            }

            System.Console.WriteLine($"=== ЗМІНА ПАРОЛЯ ({logins[currentIndex]}) ===");
            byte[] currentHash = ComputePasswordHash(ReadPassword("Введіть поточний пароль: "));
            if (!System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(hashes[currentIndex], currentHash))
            {
                System.Console.WriteLine("Помилка: поточний пароль невірний.");
                return;
            }

            string first = ReadPassword("Введіть новий пароль (не менше 4 символів): ");
            if (first.Length < 4)
            {
                System.Console.WriteLine("Помилка: новий пароль має містити щонайменше 4 символи.");
                return;
            }

            string second = ReadPassword("Повторіть новий пароль: ");
            if (first != second)
            {
                System.Console.WriteLine("Помилка: введені паролі не збігаються.");
                return;
            }

            hashes[currentIndex] = ComputePasswordHash(first);
            hasUnsavedChanges = true;
            System.Console.WriteLine("Пароль успішно змінено.");
        }

        static void RunCodeResearch()
        {
            System.Console.WriteLine("=== ДОСЛІД ІЗ КОДАМИ СИМВОЛІВ ТА UTF-8 ===");
            System.Console.Write("Введіть рядок: ");
            string sample = System.Console.ReadLine() ?? string.Empty;
            System.Console.WriteLine();

            System.Console.WriteLine($"{Fit("Символ", 10)} | {Fit("Код", 12)} | {Fit("Байт UTF-8", 12)}");
            System.Console.WriteLine(new string('-', 40));

            int i = 0;
            while (i < sample.Length)
            {
                bool surrogate = char.IsSurrogatePair(sample, i);
                int codePoint = surrogate ? char.ConvertToUtf32(sample, i) : sample[i];
                int step = surrogate ? 2 : 1;
                string glyph = sample.Substring(i, step);
                int bytes = System.Text.Encoding.UTF8.GetByteCount(glyph);

                System.Console.WriteLine($"{Fit(glyph, 10)} | {Fit($"U+{codePoint:X4}", 12)} | {bytes,12}");
                i += step;
            }

            System.Console.WriteLine(new string('-', 40));
            System.Console.WriteLine($"Підсумок: символів (UTF-16) — {sample.Length}, байтів у UTF-8 — {System.Text.Encoding.UTF8.GetByteCount(sample)}.");
        }

        static string Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var sb = new System.Text.StringBuilder(value.Length);
            bool space = true;

            for (int i = 0; i < value.Length; i++)
            {
                char ch = value[i];
                if (char.IsWhiteSpace(ch))
                {
                    if (!space)
                    {
                        sb.Append(' ');
                        space = true;
                    }
                }
                else
                {
                    sb.Append(ch);
                    space = false;
                }
            }

            if (sb.Length > 0 && sb[sb.Length - 1] == ' ')
            {
                sb.Length--;
            }

            return sb.ToString();
        }

        static string Fit(string? value, int width)
        {
            if (width <= 0)
            {
                return string.Empty;
            }

            string text = value ?? string.Empty;
            if (text.Length <= width)
            {
                return text.PadRight(width);
            }

            return width <= 3 ? new string('.', width) : text.Substring(0, width - 3) + "...";
        }

        static bool IsValidText(string normalized, int mode)
        {
            int letters = 0;
            for (int i = 0; i < normalized.Length; i++)
            {
                char ch = normalized[i];
                if (char.IsLetter(ch))
                {
                    letters++;
                    continue;
                }

                bool ok = mode switch
                {
                    1 => ch is ' ' or '-' or '\'' or '’' or '.',
                    2 => ch is ' ' or '-' or '\'' or '’',
                    _ => char.IsDigit(ch) || ch is ' ' or '-'
                };

                if (!ok)
                {
                    return false;
                }
            }

            return letters >= 2;
        }

        static string ReadValidatedText(string prompt, string errorMsg, int mode, string? current = null)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();
                if (current is not null && string.IsNullOrEmpty(raw))
                {
                    return current;
                }

                string val = Normalize(raw);
                if (!IsValidText(val, mode))
                {
                    System.Console.WriteLine(errorMsg);
                    continue;
                }
                return val;
            }
        }

        static void ShowMenu(string role, string login)
        {
            System.Console.Clear();
            System.Console.WriteLine($"=== ТРАНСПОРТНА КОМПАНІЯ (Лаб 16) | {login} [{role}] ===");
            System.Console.WriteLine("1 — Показати всі рейси");
            if (role == "адміністратор")
            {
                System.Console.WriteLine("2 — Додати рейс");
            }
            System.Console.WriteLine("3 — Знайти рейс за умовою");
            if (role == "адміністратор")
            {
                System.Console.WriteLine("4 — Змінити рейс");
                System.Console.WriteLine("5 — Видалити рейс");
            }
            System.Console.WriteLine("6 — Зведена таблиця");
            System.Console.WriteLine("7 — Зберегти у файл");
            System.Console.WriteLine("8 — Завантажити з файлу");
            System.Console.WriteLine("9 — Експорт / імпорт CSV");
            if (role == "адміністратор")
            {
                System.Console.WriteLine("10 — Довідник пунктів призначення");
                System.Console.WriteLine("11 — Підсумки по рейсах");
                System.Console.WriteLine("12 — Заповнити тестовими даними");
                System.Console.WriteLine("13 — Довідка про тему та сутності");
            }
            System.Console.WriteLine("14 — Дослід із кодами символів та UTF-8");
            System.Console.WriteLine("15 — Змінити пароль");
            System.Console.WriteLine("16 — Вийти з акаунта");
            System.Console.WriteLine("0 — Вихід з програми");
            System.Console.Write("Ваш вибір: ");
        }

        static void ShowAbout()
        {
            System.Console.WriteLine("Тема: Транспортна компанія");
            System.Console.WriteLine("Сутності: Користувач, Рейс, Пункт призначення (довідник).");
            System.Console.WriteLine("Головна сутність: Рейс (номер, водій, авто, відправлення, код призначення, дата, відстань, вага, витрата пального).");
        }

        static void RunPivotTableMenu(int[] destinationIds, System.DateTime[] tripDates, double[] distances, int count, int[] destIds, string[] destNames, int destCount)
        {
            if (destCount == 0 || count == 0)
            {
                System.Console.WriteLine("Недостатньо даних для зведенної таблиці.");
                return;
            }

            System.Console.WriteLine("1 — Кількість рейсів | 2 — Сума відстаней (км)");
            bool sumMode = ReadInt("Ваш вибір: ", 1, 2) == 2;
            System.Console.WriteLine();

            string[] months = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };
            double[,] matrix = new double[destCount, 12];

            for (int i = 0; i < count; i++)
            {
                int r = FindIndexById(destIds, destCount, destinationIds[i]);
                int c = tripDates[i].Month - 1;
                if (r >= 0 && c is >= 0 and < 12)
                {
                    matrix[r, c] += sumMode ? distances[i] : 1.0;
                }
            }

            const int wName = 14;
            const int wCell = 6;
            const int wTotal = 8;
            int lineW = wName + 12 * (wCell + 3) + (wTotal + 3);

            System.Console.Write(Fit("Пункт", wName));
            for (int m = 0; m < 12; m++)
            {
                System.Console.Write($" | {months[m],wCell}");
            }
            System.Console.WriteLine($" | {"Разом",wTotal}");
            System.Console.WriteLine(new string('-', lineW));

            double[] colTotals = new double[12];
            double grandTotal = 0;

            for (int r = 0; r < destCount; r++)
            {
                double rowTotal = 0;
                System.Console.Write(Fit(destNames[r], wName));
                for (int c = 0; c < 12; c++)
                {
                    double v = matrix[r, c];
                    rowTotal += v;
                    colTotals[c] += v;
                    System.Console.Write(sumMode ? $" | {v,wCell:F0}" : $" | {(int)v,wCell}");
                }
                grandTotal += rowTotal;
                System.Console.WriteLine(sumMode ? $" | {rowTotal,wTotal:F1}" : $" | {(int)rowTotal,wTotal}");
            }

            System.Console.WriteLine(new string('-', lineW));
            System.Console.Write(Fit("Разом", wName));
            double colSum = 0;
            for (int c = 0; c < 12; c++)
            {
                colSum += colTotals[c];
                System.Console.Write(sumMode ? $" | {colTotals[c],wCell:F0}" : $" | {(int)colTotals[c],wCell}");
            }
            System.Console.WriteLine(sumMode ? $" | {grandTotal,wTotal:F1}" : $" | {(int)grandTotal,wTotal}");
            System.Console.WriteLine($"Перевірка: рядки = {grandTotal:F1}, стовпці = {colSum:F1}.");
        }

        static void ManageDestinationsMenu(int[] destIds, string[] destNames, bool[] destActive, ref int destCount, ref int nextDestId, int capacity, ref bool hasUnsavedChanges)
        {
            System.Console.WriteLine("1 — Показати | 2 — Додати | 3 — Вимкнути");
            int action = ReadInt("Ваш вибір: ", 1, 3);
            System.Console.WriteLine();

            if (action == 1)
            {
                PrintDestinationsTable(destIds, destNames, destActive, destCount, false);
                return;
            }

            if (action == 2)
            {
                if (destCount >= capacity)
                {
                    System.Console.WriteLine("Довідник заповнений.");
                    return;
                }

                string name = ReadValidatedText("Назва пункту: ", "Помилка: некоректна назва пункту.", 2);
                string lower = name.ToLowerInvariant();
                for (int i = 0; i < destCount; i++)
                {
                    if (Normalize(destNames[i]).ToLowerInvariant() == lower)
                    {
                        System.Console.WriteLine($"Помилка: такий пункт уже є (код {destIds[i]}).");
                        return;
                    }
                }

                destIds[destCount] = nextDestId++;
                destNames[destCount] = name;
                destActive[destCount] = true;
                destCount++;
                hasUnsavedChanges = true;
                System.Console.WriteLine($"Додано «{destNames[destCount - 1]}» (код {destIds[destCount - 1]}).");
                return;
            }

            if (destCount == 0)
            {
                System.Console.WriteLine("Довідник порожній.");
                return;
            }

            PrintDestinationsTable(destIds, destNames, destActive, destCount, false);
            int code = ReadInt("Код пункту для вимкнення: ", 1, 1000000);
            int idx = FindIndexById(destIds, destCount, code);
            if (idx < 0)
            {
                System.Console.WriteLine("Код не знайдено.");
                return;
            }

            destActive[idx] = false;
            hasUnsavedChanges = true;
            System.Console.WriteLine($"Пункт «{destNames[idx]}» вимкнено.");
        }

        static void PrintDestinationsTable(int[] ids, string[] names, bool[] active, int count, bool onlyActive)
        {
            int shown = 0;
            for (int i = 0; i < count; i++)
            {
                if (onlyActive && !active[i])
                {
                    continue;
                }
                if (shown == 0)
                {
                    System.Console.WriteLine($"{"Код",6} | {Fit("Пункт призначення", 24)} | {Fit("Стан", 10)}");
                    System.Console.WriteLine(new string('-', 46));
                }
                System.Console.WriteLine($"{ids[i],6} | {Fit(names[i], 24)} | {Fit(active[i] ? "активний" : "вимкнений", 10)}");
                shown++;
            }
            if (shown == 0)
            {
                System.Console.WriteLine("Немає позицій для показу.");
            }
        }

        static int FindIndexById(int[] ids, int count, int targetId)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == targetId)
                {
                    return i;
                }
            }
            return -1;
        }

        static string GetDestName(int[] ids, string[] names, int count, int targetId)
        {
            int idx = FindIndexById(ids, count, targetId);
            return idx >= 0 ? names[idx] : $"Невідомо ({targetId})";
        }

        static bool HasActiveDest(bool[] active, int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (active[i])
                {
                    return true;
                }
            }
            return false;
        }

        static int SelectActiveDestId(int[] ids, string[] names, bool[] active, int count)
        {
            PrintDestinationsTable(ids, names, active, count, true);
            while (true)
            {
                int code = ReadInt("Код активного пункту призначення: ", 1, 1000000);
                int idx = FindIndexById(ids, count, code);
                if (idx >= 0 && active[idx])
                {
                    return code;
                }
                System.Console.WriteLine("Помилка: оберіть код активного пункту зі списку.");
            }
        }

        static void AddTripRecord(
            int[] tripIds, string[] drivers, string[] vehicles, string[] origins, int[] destinationIds,
            System.DateTime[] tripDates, double[] distances, double[] cargoWeights, string[] fuelConsumptions,
            ref int count, ref int nextId, int capacity, int[] destIds, string[] destNames, bool[] destActive, int destCount, ref bool hasUnsavedChanges)
        {
            if (count >= capacity)
            {
                System.Console.WriteLine("Сховище заповнене.");
                return;
            }
            if (!HasActiveDest(destActive, destCount))
            {
                System.Console.WriteLine("Немає активних пунктів призначення. Додайте їх у довіднику.");
                return;
            }

            string driver = ReadValidatedText("Водій (Прізвище І.Б.): ", "Помилка: некоректне ім'я водія.", 1);
            string vehicle = ReadValidatedText("Автомобіль: ", "Помилка: некоректна назва авто.", 3);
            string origin = ReadValidatedText("Пункт відправлення: ", "Помилка: некоректна назва пункту.", 2);
            int destId = SelectActiveDestId(destIds, destNames, destActive, destCount);
            System.DateTime date = ReadDate("Дата рейсу (dd.MM.yyyy): ");
            double dist = ReadDouble("Відстань (км): ", 0.1, 20000.0);
            double weight = ReadDouble("Вага вантажу (т): ", 0.0, 5000.0);
            string fuel = ReadFuel("Витрата пального (л/100 км): ");

            int idx = count++;
            tripIds[idx] = nextId++;
            drivers[idx] = driver;
            vehicles[idx] = vehicle;
            origins[idx] = origin;
            destinationIds[idx] = destId;
            tripDates[idx] = date;
            distances[idx] = dist;
            cargoWeights[idx] = weight;
            fuelConsumptions[idx] = fuel;
            hasUnsavedChanges = true;

            System.Console.WriteLine($"Рейс №{tripIds[idx]} додано.");
        }

        static void EditTripRecord(
            int[] tripIds, string[] drivers, string[] vehicles, string[] origins, int[] destinationIds,
            System.DateTime[] tripDates, double[] distances, double[] cargoWeights, string[] fuelConsumptions,
            int count, int[] destIds, string[] destNames, bool[] destActive, int destCount, ref bool hasUnsavedChanges)
        {
            if (count == 0)
            {
                System.Console.WriteLine("Сховище порожнє.");
                return;
            }

            PrintTripsTable(tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, count, destIds, destNames, destCount);
            int id = ReadInt("Номер рейсу для зміни: ", 1, 1000000);
            int idx = FindIndexById(tripIds, count, id);
            if (idx < 0)
            {
                System.Console.WriteLine("Рейс не знайдено.");
                return;
            }

            drivers[idx] = ReadValidatedText($"Водій [{drivers[idx]}]: ", "Помилка: некоректне ім'я.", 1, drivers[idx]);
            vehicles[idx] = ReadValidatedText($"Авто [{vehicles[idx]}]: ", "Помилка: некоректне авто.", 3, vehicles[idx]);
            origins[idx] = ReadValidatedText($"Відправлення [{origins[idx]}]: ", "Помилка: некоректний пункт.", 2, origins[idx]);

            if (HasActiveDest(destActive, destCount))
            {
                PrintDestinationsTable(destIds, destNames, destActive, destCount, true);
                while (true)
                {
                    System.Console.Write($"Код призначення [{destinationIds[idx]}]: ");
                    string? raw = System.Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(raw))
                    {
                        break;
                    }
                    if (int.TryParse(raw.Trim(), out int code) && FindIndexById(destIds, destCount, code) is int dIdx and >= 0 && destActive[dIdx])
                    {
                        destinationIds[idx] = code;
                        break;
                    }
                    System.Console.WriteLine("Помилка: оберіть код активного пункту або натисніть Enter.");
                }
            }

            string dStr = tripDates[idx].ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);
            tripDates[idx] = ReadDate($"Дата [{dStr}]: ", tripDates[idx]);
            distances[idx] = ReadDouble($"Відстань [{distances[idx]:F1}]: ", 0.1, 20000.0, distances[idx]);
            cargoWeights[idx] = ReadDouble($"Вага [{cargoWeights[idx]:F1}]: ", 0.0, 5000.0, cargoWeights[idx]);
            fuelConsumptions[idx] = ReadFuel($"Витрата [{fuelConsumptions[idx]}]: ", fuelConsumptions[idx]);
            hasUnsavedChanges = true;

            System.Console.WriteLine($"Рейс №{tripIds[idx]} оновлено.");
        }

        static void DeleteTripRecord(
            int[] tripIds, string[] drivers, string[] vehicles, string[] origins, int[] destinationIds,
            System.DateTime[] tripDates, double[] distances, double[] cargoWeights, string[] fuelConsumptions,
            ref int count, int[] destIds, string[] destNames, int destCount, ref bool hasUnsavedChanges)
        {
            if (count == 0)
            {
                System.Console.WriteLine("Сховище порожнє.");
                return;
            }

            PrintTripsTable(tripIds, drivers, vehicles, origins, destinationIds, tripDates, distances, cargoWeights, fuelConsumptions, count, destIds, destNames, destCount);
            int id = ReadInt("Номер рейсу для видалення: ", 1, 1000000);
            int idx = FindIndexById(tripIds, count, id);
            if (idx < 0)
            {
                System.Console.WriteLine("Рейс не знайдено.");
                return;
            }

            if (!ReadYesNo($"Видалити рейс №{tripIds[idx]} ({drivers[idx]})? (так/ні): "))
            {
                System.Console.WriteLine("Скасовано.");
                return;
            }

            for (int i = idx; i < count - 1; i++)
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

            count--;
            hasUnsavedChanges = true;
            System.Console.WriteLine($"Рейс №{id} видалено.");
        }

        static void SearchTripsMenu(
            int[] tripIds, string[] drivers, string[] vehicles, string[] origins, int[] destinationIds,
            System.DateTime[] tripDates, double[] distances, double[] cargoWeights, string[] fuelConsumptions,
            int count, int[] destIds, string[] destNames, int destCount)
        {
            if (count == 0)
            {
                System.Console.WriteLine("Сховище порожнє.");
                return;
            }

            System.Console.WriteLine("1 — За текстом у полях | 2 — За числом у діапазоні");
            int mode = ReadInt("Ваш вибір: ", 1, 2);

            if (mode == 1)
            {
                bool startsOnly = ReadInt("1 — Будь-де | 2 — З початку: ", 1, 2) == 2;
                System.Console.Write("Запит: ");
                string q = Normalize(System.Console.ReadLine()).ToLowerInvariant();
                if (q.Length == 0)
                {
                    System.Console.WriteLine("Порожній запит.");
                    return;
                }

                int found = 0;
                for (int i = 0; i < count; i++)
                {
                    string dName = GetDestName(destIds, destNames, destCount, destinationIds[i]);
                    bool m1 = MatchText(drivers[i], q, startsOnly);
                    bool m2 = MatchText(vehicles[i], q, startsOnly);
                    bool m3 = MatchText(origins[i], q, startsOnly);
                    bool m4 = MatchText(dName, q, startsOnly);

                    if (m1 || m2 || m3 || m4)
                    {
                        if (found == 0)
                        {
                            PrintTableHeader();
                        }
                        PrintTripRow(tripIds[i], drivers[i], vehicles[i], origins[i], dName, tripDates[i], distances[i], cargoWeights[i], fuelConsumptions[i]);
                        found++;
                    }
                }
                System.Console.WriteLine($"Знайдено: {found}.");
                return;
            }

            double[] arr = ReadInt("1 — Відстань | 2 — Вага: ", 1, 2) == 1 ? distances : cargoWeights;
            double minV = ReadDouble("Від: ", 0, 100000);
            double maxV = ReadDouble("До: ", 0, 100000);
            if (minV > maxV)
            {
                System.Console.WriteLine("Помилка: нижня межа більша за верхню.");
                return;
            }

            int countFound = 0;
            for (int i = 0; i < count; i++)
            {
                if (arr[i] >= minV && arr[i] <= maxV)
                {
                    if (countFound == 0)
                    {
                        PrintTableHeader();
                    }
                    PrintTripRow(tripIds[i], drivers[i], vehicles[i], origins[i], GetDestName(destIds, destNames, destCount, destinationIds[i]), tripDates[i], distances[i], cargoWeights[i], fuelConsumptions[i]);
                    countFound++;
                }
            }
            System.Console.WriteLine($"Знайдено: {countFound}.");
        }

        static bool MatchText(string field, string lowerQuery, bool startsOnly)
        {
            string f = Normalize(field).ToLowerInvariant();
            return startsOnly ? f.StartsWith(lowerQuery, System.StringComparison.Ordinal) : f.Contains(lowerQuery, System.StringComparison.Ordinal);
        }

        static void ShowSummaryReport(int[] tripIds, double[] distances, string[] fuelConsumptions, int count)
        {
            if (count == 0)
            {
                System.Console.WriteLine("Сховище порожнє.");
                return;
            }

            double sumDist = 0, sumFuel = 0;
            int fuelOk = 0;
            double minD = distances[0], maxD = distances[0];
            int minId = tripIds[0], maxId = tripIds[0];

            for (int i = 0; i < count; i++)
            {
                sumDist += distances[i];
                if (distances[i] > maxD) { maxD = distances[i]; maxId = tripIds[i]; }
                if (distances[i] < minD) { minD = distances[i]; minId = tripIds[i]; }
                if (TryParseFuel(fuelConsumptions[i], out double fv)) { sumFuel += fv; fuelOk++; }
            }

            System.Console.WriteLine($"Записів: {count}");
            System.Console.WriteLine($"Сер. витрата пального: {(fuelOk > 0 ? sumFuel / fuelOk : 0):F2} л/100 км");
            System.Console.WriteLine($"Макс. відстань: {maxD:F1} км (№{maxId}), мін.: {minD:F1} км (№{minId}), сер.: {sumDist / count:F2} км");
        }

        static void SeedSampleData(
            int[] tripIds, string[] drivers, string[] vehicles, string[] origins, int[] destinationIds,
            System.DateTime[] tripDates, double[] distances, double[] cargoWeights, string[] fuelConsumptions,
            ref int count, ref int nextId, int capacity, int[] destIds, string[] destNames, bool[] destActive, ref int destCount, ref int nextDestId, ref bool hasUnsavedChanges)
        {
            if (destCount == 0)
            {
                string[] initD = { "Варшава", "Прага", "Берлін", "Відень", "Краків" };
                for (int i = 0; i < initD.Length && destCount < capacity; i++)
                {
                    destIds[destCount] = nextDestId++;
                    destNames[destCount] = initD[i];
                    destActive[destCount] = true;
                    destCount++;
                }
            }

            int[] activeCodes = new int[destCount];
            int aCount = 0;
            for (int i = 0; i < destCount; i++)
            {
                if (destActive[i])
                {
                    activeCodes[aCount++] = destIds[i];
                }
            }

            if (aCount == 0)
            {
                return;
            }

            string[] sDrivers = { "Коваленко О.І.", "Мельник В.П.", "Шевченко М.А.", "Бондар Т.С.", "Ткаченко І.В.", "Кравчук Р.О." };
            string[] sVehicles = { "MAN TGX", "Volvo FH16", "DAF XF", "MAN TGX", "Scania R500", "Volvo FH16" };
            string[] sOrigins = { "Київ", "Львів", "Одеса", "Дніпро", "Харків", "Ужгород" };
            var sDates = new[] { new System.DateTime(2026, 1, 15), new System.DateTime(2026, 2, 12), new System.DateTime(2026, 2, 24), new System.DateTime(2026, 4, 18), new System.DateTime(2026, 7, 20), new System.DateTime(2026, 11, 22) };
            double[] sDist = { 780, 840, 1150, 1290, 620, 910 };
            double[] sWeight = { 18.5, 22.0, 14.2, 19.8, 16.4, 21.5 };
            string[] sFuel = { "28.4", "31.2", "26.5", "29.0", "27.8", "32.1" };

            int added = 0;
            for (int i = 0; i < sDrivers.Length && count < capacity; i++)
            {
                int idx = count++;
                tripIds[idx] = nextId++;
                drivers[idx] = sDrivers[i];
                vehicles[idx] = sVehicles[i];
                origins[idx] = sOrigins[i];
                destinationIds[idx] = activeCodes[i % aCount];
                tripDates[idx] = sDates[i];
                distances[idx] = sDist[i];
                cargoWeights[idx] = sWeight[i];
                fuelConsumptions[idx] = sFuel[i];
                added++;
            }

            if (added > 0)
            {
                hasUnsavedChanges = true;
            }

            System.Console.WriteLine($"Додано тестових рейсів: {added}. Усього: {count}.");
        }

        static bool TryParseFuel(string raw, out double val)
        {
            string norm = (raw ?? string.Empty).Trim().Replace(',', '.');
            return double.TryParse(norm, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out val) && val is > 0 and <= 200;
        }

        static void PrintTableHeader()
        {
            System.Console.WriteLine($"{"№",4} | {Fit("Водій", 16)} | {Fit("Авто", 13)} | {Fit("Відправлення", 13)} | {Fit("Призначення", 15)} | {"Дата",10} | {"Км",7} | {"Тонн",6} | {"Витрата",8}");
            System.Console.WriteLine(new string('-', 109));
        }

        static void PrintTripRow(int id, string driver, string vehicle, string origin, string dest, System.DateTime date, double dist, double weight, string fuel)
        {
            string d = date.ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);
            System.Console.WriteLine($"{id,4} | {Fit(driver, 16)} | {Fit(vehicle, 13)} | {Fit(origin, 13)} | {Fit(dest, 15)} | {d,10} | {dist,7:F1} | {weight,6:F1} | {Fit(fuel, 8)}");
        }

        static void PrintTripsTable(int[] tripIds, string[] drivers, string[] vehicles, string[] origins, int[] destinationIds, System.DateTime[] tripDates, double[] distances, double[] cargoWeights, string[] fuelConsumptions, int count, int[] destIds, string[] destNames, int destCount)
        {
            if (count == 0)
            {
                System.Console.WriteLine("Сховище порожнє.");
                return;
            }
            PrintTableHeader();
            for (int i = 0; i < count; i++)
            {
                PrintTripRow(tripIds[i], drivers[i], vehicles[i], origins[i], GetDestName(destIds, destNames, destCount, destinationIds[i]), tripDates[i], distances[i], cargoWeights[i], fuelConsumptions[i]);
            }
            System.Console.WriteLine(new string('-', 109));
            System.Console.WriteLine($"Усього рейсів: {count}.");
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string v = Normalize(System.Console.ReadLine()).ToLowerInvariant();
                if (v == "так") return true;
                if (v == "ні") return false;
                System.Console.WriteLine("Введіть «так» або «ні».");
            }
        }

        static System.DateTime ReadDate(string prompt, System.DateTime? current = null)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();
                if (current.HasValue && string.IsNullOrWhiteSpace(raw)) return current.Value;
                if (System.DateTime.TryParseExact((raw ?? string.Empty).Trim(), "dd.MM.yyyy", inv, System.Globalization.DateTimeStyles.None, out var dt) && dt.Date <= System.DateTime.Today)
                {
                    return dt;
                }
                System.Console.WriteLine("Помилка: введіть коректну дату dd.MM.yyyy (не в майбутньому).");
            }
        }

        static string ReadFuel(string prompt, string? current = null)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();
                if (current is not null && string.IsNullOrWhiteSpace(raw)) return current;
                if (TryParseFuel(raw ?? string.Empty, out double v))
                {
                    return v.ToString("F1", System.Globalization.CultureInfo.InvariantCulture);
                }
                System.Console.WriteLine("Помилка: витрата має бути від 0.1 до 200.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                System.Console.Write(prompt);
                if (int.TryParse(System.Console.ReadLine(), out int v) && v >= min && v <= max) return v;
                System.Console.WriteLine($"Введіть ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max, double? current = null)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();
                if (current.HasValue && string.IsNullOrWhiteSpace(raw)) return current.Value;
                string norm = (raw ?? string.Empty).Trim().Replace(',', '.');
                if (double.TryParse(norm, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double v) && v >= min && v <= max)
                {
                    return v;
                }
                System.Console.WriteLine($"Введіть число від {min} до {max}.");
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