namespace TransportCompany
{
    internal class Program
    {
        static void Main()
        {
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;
            System.Console.InputEncoding = System.Text.Encoding.UTF8;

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

            int currentUserIndex = -1;
            bool running = true;

            while (running)
            {
                if (currentUserIndex < 0)
                {
                    currentUserIndex = AuthPrompt(
                        userIds,
                        userLogins,
                        userPasswordHashes,
                        userRoles,
                        ref userCount,
                        ref nextUserId,
                        userCapacity,
                        ref running);
                    continue;
                }

                string currentRole = userRoles[currentUserIndex];
                ShowMenu(currentRole, userLogins[currentUserIndex]);
                string? input = System.Console.ReadLine();
                System.Console.WriteLine();

                switch (Normalize(input))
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
                            count,
                            destIds,
                            destNames,
                            destCount);
                        Pause();
                        break;

                    case "2":
                        if (currentRole == "адміністратор")
                        {
                            AddTripRecord(
                                currentRole,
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
                                capacity,
                                destIds,
                                destNames,
                                destActive,
                                destCount);
                        }
                        else
                        {
                            System.Console.WriteLine("Невідомий пункт меню для поточної ролі.");
                        }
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
                            count,
                            destIds,
                            destNames,
                            destCount);
                        Pause();
                        break;

                    case "4":
                        if (currentRole == "адміністратор")
                        {
                            EditTripRecord(
                                currentRole,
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
                                destIds,
                                destNames,
                                destActive,
                                destCount);
                        }
                        else
                        {
                            System.Console.WriteLine("Невідомий пункт меню для поточної ролі.");
                        }
                        Pause();
                        break;

                    case "5":
                        if (currentRole == "адміністратор")
                        {
                            DeleteTripRecord(
                                currentRole,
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
                                destIds,
                                destNames,
                                destCount);
                        }
                        else
                        {
                            System.Console.WriteLine("Невідомий пункт меню для поточної ролі.");
                        }
                        Pause();
                        break;

                    case "6":
                        RunPivotTableMenu(
                            destinationIds,
                            tripDates,
                            distances,
                            count,
                            destIds,
                            destNames,
                            destCount);
                        Pause();
                        break;

                    case "7":
                        if (currentRole == "адміністратор")
                        {
                            ManageDestinationsMenu(
                                currentRole,
                                destIds,
                                destNames,
                                destActive,
                                ref destCount,
                                ref nextDestId,
                                capacity);
                        }
                        else
                        {
                            System.Console.WriteLine("Невідомий пункт меню для поточної ролі.");
                        }
                        Pause();
                        break;

                    case "8":
                        if (currentRole == "адміністратор")
                        {
                            ShowSummaryReport(
                                currentRole,
                                tripIds,
                                distances,
                                fuelConsumptions,
                                count);
                        }
                        else
                        {
                            System.Console.WriteLine("Невідомий пункт меню для поточної ролі.");
                        }
                        Pause();
                        break;

                    case "9":
                        if (currentRole == "адміністратор")
                        {
                            SeedSampleData(
                                currentRole,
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
                                capacity,
                                destIds,
                                destNames,
                                destActive,
                                ref destCount,
                                ref nextDestId);
                        }
                        else
                        {
                            System.Console.WriteLine("Невідомий пункт меню для поточної ролі.");
                        }
                        Pause();
                        break;

                    case "10":
                        if (currentRole == "адміністратор")
                        {
                            ShowAbout(currentRole);
                        }
                        else
                        {
                            System.Console.WriteLine("Невідомий пункт меню для поточної ролі.");
                        }
                        Pause();
                        break;

                    case "11":
                        RunCodeResearch();
                        Pause();
                        break;

                    case "12":
                        ChangePassword(userLogins, userPasswordHashes, currentUserIndex);
                        Pause();
                        break;

                    case "13":
                        currentUserIndex = -1;
                        System.Console.WriteLine("Виконано вихід із сеансу.");
                        Pause();
                        break;

                    case "0":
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

        static void EnsureInitialAdmin(
            int[] userIds,
            string[] userLogins,
            byte[][] userPasswordHashes,
            string[] userRoles,
            ref int userCount,
            ref int nextUserId)
        {
            if (userCount > 0)
            {
                return;
            }

            userIds[0] = nextUserId;
            userLogins[0] = "admin";
            userPasswordHashes[0] = ComputePasswordHash("admin123");
            userRoles[0] = "адміністратор";
            nextUserId++;
            userCount = 1;
        }

        static byte[] ComputePasswordHash(string password)
        {
            byte[] utf8Bytes = System.Text.Encoding.UTF8.GetBytes(password);
            return System.Security.Cryptography.SHA256.HashData(utf8Bytes);
        }

        static string ReadPassword(string prompt)
        {
            System.Console.Write(prompt);
            System.Text.StringBuilder passwordBuilder = new System.Text.StringBuilder();

            while (true)
            {
                System.ConsoleKeyInfo key = System.Console.ReadKey(intercept: true);

                if (key.Key == System.ConsoleKey.Enter)
                {
                    System.Console.WriteLine();
                    return passwordBuilder.ToString();
                }

                if (key.Key == System.ConsoleKey.Backspace)
                {
                    if (passwordBuilder.Length > 0)
                    {
                        passwordBuilder.Length--;
                    }
                    continue;
                }

                if (!char.IsControl(key.KeyChar))
                {
                    passwordBuilder.Append(key.KeyChar);
                }
            }
        }

        static int AuthPrompt(
            int[] userIds,
            string[] userLogins,
            byte[][] userPasswordHashes,
            string[] userRoles,
            ref int userCount,
            ref int nextUserId,
            int userCapacity,
            ref bool running)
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
                return LoginUser(userLogins, userPasswordHashes, userCount);
            }

            if (choice == "2")
            {
                return RegisterUser(userIds, userLogins, userPasswordHashes, userRoles, ref userCount, ref nextUserId, userCapacity);
            }

            if (choice == "0")
            {
                running = false;
                System.Console.WriteLine("Роботу завершено.");
                return -1;
            }

            System.Console.WriteLine("Помилка: оберіть 1, 2 або 0.");
            Pause();
            return -1;
        }

        static int LoginUser(string[] userLogins, byte[][] userPasswordHashes, int userCount)
        {
            System.Console.Write("Логін: ");
            string login = Normalize(System.Console.ReadLine()).ToLowerInvariant();
            string password = ReadPassword("Пароль: ");

            int foundIndex = -1;
            for (int i = 0; i < userCount; i++)
            {
                if (userLogins[i].ToLowerInvariant() == login)
                {
                    foundIndex = i;
                    break;
                }
            }

            byte[] inputHash = ComputePasswordHash(password);

            if (foundIndex < 0 ||
                userPasswordHashes[foundIndex] is null ||
                !System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(userPasswordHashes[foundIndex], inputHash))
            {
                System.Console.WriteLine("Невірний логін або пароль.");
                Pause();
                return -1;
            }

            System.Console.WriteLine($"Вхід виконано. Вітаємо, {userLogins[foundIndex]}.");
            Pause();
            return foundIndex;
        }

        static int RegisterUser(
            int[] userIds,
            string[] userLogins,
            byte[][] userPasswordHashes,
            string[] userRoles,
            ref int userCount,
            ref int nextUserId,
            int userCapacity)
        {
            if (userCount >= userCapacity)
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

                bool exists = false;
                string candidateLower = login.ToLowerInvariant();
                for (int i = 0; i < userCount; i++)
                {
                    if (userLogins[i].ToLowerInvariant() == candidateLower)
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

            int index = userCount;
            userIds[index] = nextUserId;
            userLogins[index] = login;
            userPasswordHashes[index] = ComputePasswordHash(password);
            userRoles[index] = "користувач";

            nextUserId++;
            userCount++;

            System.Console.WriteLine($"Реєстрацію завершено. Призначена роль: {userRoles[index]}.");
            Pause();
            return index;
        }

        static void ChangePassword(string[] userLogins, byte[][] userPasswordHashes, int currentUserIndex)
        {
            if (currentUserIndex < 0 || userPasswordHashes[currentUserIndex] is null)
            {
                System.Console.WriteLine("Помилка: користувача не авторизовано.");
                return;
            }

            System.Console.WriteLine($"=== ЗМІНА ПАРОЛЯ ({userLogins[currentUserIndex]}) ===");
            string currentPassword = ReadPassword("Введіть поточний пароль: ");
            byte[] currentHash = ComputePasswordHash(currentPassword);

            if (!System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(userPasswordHashes[currentUserIndex], currentHash))
            {
                System.Console.WriteLine("Помилка: поточний пароль невірний.");
                return;
            }

            string firstNewPassword = ReadPassword("Введіть новий пароль (не менше 4 символів): ");
            if (firstNewPassword.Length < 4)
            {
                System.Console.WriteLine("Помилка: новий пароль має містити щонайменше 4 символи.");
                return;
            }

            string secondNewPassword = ReadPassword("Повторіть новий пароль: ");
            if (firstNewPassword != secondNewPassword)
            {
                System.Console.WriteLine("Помилка: введені паролі не збігаються.");
                return;
            }

            userPasswordHashes[currentUserIndex] = ComputePasswordHash(firstNewPassword);
            System.Console.WriteLine("Пароль успішно змінено.");
        }

        static void RunCodeResearch()
        {
            System.Console.WriteLine("=== ДОСЛІД ІЗ КОДАМИ СИМВОЛІВ ТА UTF-8 ===");
            System.Console.Write("Введіть рядок (латиниця, кирилиця або емодзі): ");
            string sample = System.Console.ReadLine() ?? string.Empty;
            System.Console.WriteLine();

            System.Console.WriteLine($"{Fit("Символ", 10)} | {Fit("Код", 12)} | {Fit("Байт UTF-8", 12)}");
            System.Console.WriteLine(new string('-', 40));

            int i = 0;
            while (i < sample.Length)
            {
                int codePoint;
                string glyph;
                int step;

                if (char.IsSurrogatePair(sample, i))
                {
                    codePoint = char.ConvertToUtf32(sample, i);
                    glyph = sample.Substring(i, 2);
                    step = 2;
                }
                else
                {
                    codePoint = sample[i];
                    glyph = sample.Substring(i, 1);
                    step = 1;
                }

                int utf8Bytes = System.Text.Encoding.UTF8.GetByteCount(glyph);
                string hexCode = $"U+{codePoint:X4}";
                System.Console.WriteLine($"{Fit(glyph, 10)} | {Fit(hexCode, 12)} | {utf8Bytes,12}");

                i += step;
            }

            int totalChars = sample.Length;
            int totalUtf8Bytes = System.Text.Encoding.UTF8.GetByteCount(sample);
            System.Console.WriteLine(new string('-', 40));
            System.Console.WriteLine($"Підсумок: символів (UTF-16 одиниць) — {totalChars}, байтів у UTF-8 — {totalUtf8Bytes}.");
        }

        static string Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            System.Text.StringBuilder builder = new System.Text.StringBuilder(value.Length);
            bool previousWasSpace = true;

            for (int i = 0; i < value.Length; i++)
            {
                char ch = value[i];
                if (char.IsWhiteSpace(ch))
                {
                    if (!previousWasSpace)
                    {
                        builder.Append(' ');
                        previousWasSpace = true;
                    }
                }
                else
                {
                    builder.Append(ch);
                    previousWasSpace = false;
                }
            }

            if (builder.Length > 0 && builder[builder.Length - 1] == ' ')
            {
                builder.Length--;
            }

            return builder.ToString();
        }

        static string Fit(string? value, int width)
        {
            if (width <= 0)
            {
                return string.Empty;
            }

            string text = value ?? string.Empty;
            if (text.Length == width)
            {
                return text;
            }

            if (text.Length < width)
            {
                return text.PadRight(width);
            }

            if (width <= 3)
            {
                return new string('.', width);
            }

            return text.Substring(0, width - 3) + "...";
        }

        static bool IsValidPersonName(string normalized)
        {
            int letterCount = 0;

            for (int i = 0; i < normalized.Length; i++)
            {
                char ch = normalized[i];
                if (char.IsLetter(ch))
                {
                    letterCount++;
                }
                else if (ch != ' ' && ch != '-' && ch != '\'' && ch != '’' && ch != '.')
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static bool IsValidPlaceName(string normalized)
        {
            int letterCount = 0;

            for (int i = 0; i < normalized.Length; i++)
            {
                char ch = normalized[i];
                if (char.IsLetter(ch))
                {
                    letterCount++;
                }
                else if (ch != ' ' && ch != '-' && ch != '\'' && ch != '’')
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static bool IsValidVehicleName(string normalized)
        {
            int letterCount = 0;

            for (int i = 0; i < normalized.Length; i++)
            {
                char ch = normalized[i];
                if (char.IsLetter(ch))
                {
                    letterCount++;
                }
                else if (!char.IsDigit(ch) && ch != ' ' && ch != '-')
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static void ShowMenu(string role, string login)
        {
            System.Console.Clear();
            System.Console.WriteLine($"=== ТРАНСПОРТНА КОМПАНІЯ (Лабораторна 14) | Користувач: {login} [{role}] ===");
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

            if (role == "адміністратор")
            {
                System.Console.WriteLine("7 — Довідник пунктів призначення");
                System.Console.WriteLine("8 — Підсумки по рейсах");
                System.Console.WriteLine("9 — Заповнити тестовими даними");
                System.Console.WriteLine("10 — Довідка про тему та сутності");
            }

            System.Console.WriteLine("11 — Дослід із кодами символів та UTF-8");
            System.Console.WriteLine("12 — Змінити пароль");
            System.Console.WriteLine("13 — Вийти з акаунта");
            System.Console.WriteLine("0 — Вихід з програми");
            System.Console.Write("Ваш вибір: ");
        }

        static void ShowAbout(string role)
        {
            if (role != "адміністратор")
            {
                System.Console.WriteLine("Доступ заборонено: дія доступна лише адміністратору.");
                return;
            }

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

        static void RunPivotTableMenu(
            int[] destinationIds,
            System.DateTime[] tripDates,
            double[] distances,
            int count,
            int[] destIds,
            string[] destNames,
            int destCount)
        {
            System.Console.WriteLine("Оберіть показник для зведеної таблиці:");
            System.Console.WriteLine("1 — Кількість рейсів");
            System.Console.WriteLine("2 — Сума відстаней (км)");
            int mode = ReadInt("Ваш вибір: ", 1, 2);
            System.Console.WriteLine();

            ShowPivotTable(
                destinationIds,
                tripDates,
                distances,
                count,
                destIds,
                destNames,
                destCount,
                mode == 2);
        }

        static void ShowPivotTable(
            int[] destinationIds,
            System.DateTime[] tripDates,
            double[] distances,
            int count,
            int[] destIds,
            string[] destNames,
            int destCount,
            bool sumDistanceMode)
        {
            if (destCount == 0)
            {
                System.Console.WriteLine("Довідник пунктів призначення порожній. Неможливо побудувати зведену таблицю.");
                return;
            }

            if (count == 0)
            {
                System.Console.WriteLine("Сховище рейсів порожнє. Немає даних для зведеної таблиці.");
                return;
            }

            const int monthsCount = 12;
            string[] monthLabels = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };
            double[,] matrix = new double[destCount, monthsCount];

            for (int i = 0; i < count; i++)
            {
                int rowIndex = FindDestinationIndexById(destIds, destCount, destinationIds[i]);
                int colIndex = tripDates[i].Month - 1;

                if (rowIndex >= 0 && colIndex >= 0 && colIndex < monthsCount)
                {
                    matrix[rowIndex, colIndex] += sumDistanceMode ? distances[i] : 1.0;
                }
            }

            string modeTitle = sumDistanceMode ? "Сумарна відстань рейсів (км)" : "Кількість рейсів";
            System.Console.WriteLine($"=== ЗВЕДЕНА ТАБЛИЦЯ: {modeTitle} ===");

            const int nameWidth = 14;
            const int cellWidth = 6;
            const int totalWidth = 8;

            System.Console.Write(Fit("Пункт", nameWidth));
            for (int m = 0; m < monthsCount; m++)
            {
                System.Console.Write($" | {monthLabels[m],cellWidth}");
            }
            System.Console.WriteLine($" | {"Разом",totalWidth}");

            int lineWidth = nameWidth + monthsCount * (cellWidth + 3) + (totalWidth + 3);
            System.Console.WriteLine(new string('-', lineWidth));

            double[] colTotals = new double[monthsCount];
            double sumOfRowTotals = 0.0;

            for (int r = 0; r < destCount; r++)
            {
                double rowTotal = 0.0;
                System.Console.Write(Fit(destNames[r], nameWidth));

                for (int c = 0; c < monthsCount; c++)
                {
                    double cell = matrix[r, c];
                    rowTotal += cell;
                    colTotals[c] += cell;

                    if (sumDistanceMode)
                    {
                        System.Console.Write($" | {cell,cellWidth:F0}");
                    }
                    else
                    {
                        System.Console.Write($" | {(int)cell,cellWidth}");
                    }
                }

                sumOfRowTotals += rowTotal;

                if (sumDistanceMode)
                {
                    System.Console.WriteLine($" | {rowTotal,totalWidth:F1}");
                }
                else
                {
                    System.Console.WriteLine($" | {(int)rowTotal,totalWidth}");
                }
            }

            System.Console.WriteLine(new string('-', lineWidth));
            System.Console.Write(Fit("Разом", nameWidth));

            double sumOfColTotals = 0.0;
            for (int c = 0; c < monthsCount; c++)
            {
                sumOfColTotals += colTotals[c];
                if (sumDistanceMode)
                {
                    System.Console.Write($" | {colTotals[c],cellWidth:F0}");
                }
                else
                {
                    System.Console.Write($" | {(int)colTotals[c],cellWidth}");
                }
            }

            if (sumDistanceMode)
            {
                System.Console.WriteLine($" | {sumOfRowTotals,totalWidth:F1}");
            }
            else
            {
                System.Console.WriteLine($" | {(int)sumOfRowTotals,totalWidth}");
            }

            System.Console.WriteLine(new string('-', lineWidth));
            bool totalsMatch = System.Math.Abs(sumOfRowTotals - sumOfColTotals) < 0.0001;
            System.Console.WriteLine($"Перевірка підсумків: сума рядків = {sumOfRowTotals:F1}, сума стовпців = {sumOfColTotals:F1} (збігаються: {(totalsMatch ? "так" : "ні")}).");
        }

        static void ManageDestinationsMenu(
            string role,
            int[] destIds,
            string[] destNames,
            bool[] destActive,
            ref int destCount,
            ref int nextDestId,
            int capacity)
        {
            if (role != "адміністратор")
            {
                System.Console.WriteLine("Доступ заборонено: керування довідником доступне лише адміністратору.");
                return;
            }

            System.Console.WriteLine("=== ДОВІДНИК ПУНКТІВ ПРИЗНАЧЕННЯ ===");
            System.Console.WriteLine("1 — Показати всі позиції довідника");
            System.Console.WriteLine("2 — Додати пункт призначення");
            System.Console.WriteLine("3 — Вимкнути пункт призначення");
            int action = ReadInt("Ваш вибір: ", 1, 3);
            System.Console.WriteLine();

            if (action == 1)
            {
                PrintDestinationsTable(destIds, destNames, destActive, destCount, false);
            }
            else if (action == 2)
            {
                AddDestination(destIds, destNames, destActive, ref destCount, ref nextDestId, capacity);
            }
            else
            {
                DisableDestination(destIds, destNames, destActive, destCount);
            }
        }

        static void PrintDestinationsTable(
            int[] destIds,
            string[] destNames,
            bool[] destActive,
            int destCount,
            bool onlyActive)
        {
            if (destCount == 0)
            {
                System.Console.WriteLine("Довідник пунктів призначення порожній.");
                return;
            }

            int shown = 0;

            for (int i = 0; i < destCount; i++)
            {
                if (onlyActive && !destActive[i])
                {
                    continue;
                }

                if (shown == 0)
                {
                    System.Console.WriteLine($"{"Код",6} | {Fit("Пункт призначення", 24)} | {Fit("Стан", 10)}");
                    System.Console.WriteLine(new string('-', 46));
                }

                string status = destActive[i] ? "активний" : "вимкнений";
                System.Console.WriteLine($"{destIds[i],6} | {Fit(destNames[i], 24)} | {Fit(status, 10)}");
                shown++;
            }

            if (shown == 0)
            {
                System.Console.WriteLine("Активних позицій у довіднику немає.");
                return;
            }

            System.Console.WriteLine(new string('-', 46));
            System.Console.WriteLine($"Показано позицій: {shown}.");
        }

        static void AddDestination(
            int[] destIds,
            string[] destNames,
            bool[] destActive,
            ref int destCount,
            ref int nextDestId,
            int capacity)
        {
            if (destCount >= capacity)
            {
                System.Console.WriteLine("Довідник заповнений. Додавання неможливе.");
                return;
            }

            string name = ReadPlaceName("Введіть назву пункту призначення: ");
            string normalizedLower = name.ToLowerInvariant();

            for (int i = 0; i < destCount; i++)
            {
                if (Normalize(destNames[i]).ToLowerInvariant() == normalizedLower)
                {
                    System.Console.WriteLine($"Помилка: пункт призначення «{destNames[i]}» уже є в довіднику (код {destIds[i]}).");
                    return;
                }
            }

            destIds[destCount] = nextDestId;
            destNames[destCount] = name;
            destActive[destCount] = true;

            nextDestId++;
            destCount++;

            System.Console.WriteLine($"Додано пункт «{destNames[destCount - 1]}» з кодом {destIds[destCount - 1]}.");
        }

        static void DisableDestination(
            int[] destIds,
            string[] destNames,
            bool[] destActive,
            int destCount)
        {
            if (destCount == 0)
            {
                System.Console.WriteLine("Довідник порожній. Немає чого вимикати.");
                return;
            }

            PrintDestinationsTable(destIds, destNames, destActive, destCount, false);
            System.Console.WriteLine();
            int code = ReadInt("Введіть код пункту призначення для вимкнення: ", 1, 1000000);

            int index = FindDestinationIndexById(destIds, destCount, code);
            if (index < 0)
            {
                System.Console.WriteLine($"Позицію з кодом {code} не знайдено.");
                return;
            }

            if (!destActive[index])
            {
                System.Console.WriteLine($"Пункт «{destNames[index]}» уже вимкнений.");
                return;
            }

            destActive[index] = false;
            System.Console.WriteLine($"Пункт «{destNames[index]}» (код {code}) вимкнено. У старих рейсах його назва збережеться.");
        }

        static int FindDestinationIndexById(int[] destIds, int destCount, int targetId)
        {
            for (int i = 0; i < destCount; i++)
            {
                if (destIds[i] == targetId)
                {
                    return i;
                }
            }

            return -1;
        }

        static string GetDestinationNameById(int[] destIds, string[] destNames, int destCount, int targetId)
        {
            int index = FindDestinationIndexById(destIds, destCount, targetId);
            if (index >= 0)
            {
                return destNames[index];
            }

            return $"Невідомо ({targetId})";
        }

        static bool HasActiveDestinations(bool[] destActive, int destCount)
        {
            for (int i = 0; i < destCount; i++)
            {
                if (destActive[i])
                {
                    return true;
                }
            }

            return false;
        }

        static int SelectActiveDestinationId(int[] destIds, string[] destNames, bool[] destActive, int destCount)
        {
            System.Console.WriteLine("Доступні активні пункти призначення:");
            PrintDestinationsTable(destIds, destNames, destActive, destCount, true);

            while (true)
            {
                int code = ReadInt("Введіть код пункту призначення зі списку: ", 1, 1000000);
                int index = FindDestinationIndexById(destIds, destCount, code);

                if (index < 0)
                {
                    System.Console.WriteLine("Помилка: позиції з таким кодом немає в довіднику.");
                    continue;
                }

                if (!destActive[index])
                {
                    System.Console.WriteLine("Помилка: ця позиція вимкнена, оберіть активний пункт.");
                    continue;
                }

                return code;
            }
        }

        static void AddTripRecord(
            string role,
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
            int capacity,
            int[] destIds,
            string[] destNames,
            bool[] destActive,
            int destCount)
        {
            if (role != "адміністратор")
            {
                System.Console.WriteLine("Доступ заборонено: додавати рейси може лише адміністратор.");
                return;
            }

            if (count >= capacity)
            {
                System.Console.WriteLine("Сховище заповнене (досягнуто ліміту записів). Додавання неможливе.");
                return;
            }

            if (!HasActiveDestinations(destActive, destCount))
            {
                System.Console.WriteLine("Помилка: у довіднику немає жодного активного пункту призначення. Спочатку додайте його в пункті 7.");
                return;
            }

            string driver = ReadPersonName("Введіть прізвище та ініціали водія: ");
            string vehicle = ReadVehicleName("Введіть автомобіль: ");
            string origin = ReadPlaceName("Введіть пункт відправлення: ");
            int destinationId = SelectActiveDestinationId(destIds, destNames, destActive, destCount);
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

        static void SeedSampleData(
            string role,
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
            int capacity,
            int[] destIds,
            string[] destNames,
            bool[] destActive,
            ref int destCount,
            ref int nextDestId)
        {
            if (role != "адміністратор")
            {
                System.Console.WriteLine("Доступ заборонено: заповнення тестовими даними доступне лише адміністратору.");
                return;
            }

            if (destCount == 0)
            {
                string[] initialDests = { "Варшава", "Прага", "Берлін", "Відень", "Краків" };
                for (int i = 0; i < initialDests.Length && destCount < capacity; i++)
                {
                    destIds[destCount] = nextDestId;
                    destNames[destCount] = Normalize(initialDests[i]);
                    destActive[destCount] = true;
                    nextDestId++;
                    destCount++;
                }
            }

            if (!HasActiveDestinations(destActive, destCount))
            {
                System.Console.WriteLine("У довіднику немає активних пунктів призначення для створення тестових рейсів.");
                return;
            }

            int[] activeCodes = new int[destCount];
            int activeCount = 0;
            for (int i = 0; i < destCount; i++)
            {
                if (destActive[i])
                {
                    activeCodes[activeCount] = destIds[i];
                    activeCount++;
                }
            }

            string[] sampleDrivers = { "Коваленко О.І.", "Мельник В.П.", "Шевченко М.А.", "Бондар Т.С.", "Ткаченко І.В.", "Кравчук Р.О." };
            string[] sampleVehicles = { "MAN TGX", "Volvo FH16", "DAF XF", "MAN TGX", "Scania R500", "Volvo FH16" };
            string[] sampleOrigins = { "Київ", "Львів", "Одеса", "Дніпро", "Харків", "Ужгород" };
            System.DateTime[] sampleDates =
            {
                new System.DateTime(2026, 1, 15),
                new System.DateTime(2026, 2, 12),
                new System.DateTime(2026, 2, 24),
                new System.DateTime(2026, 4, 18),
                new System.DateTime(2026, 7, 20),
                new System.DateTime(2026, 11, 22)
            };
            double[] sampleDistances = { 780.0, 840.0, 1150.0, 1290.0, 620.0, 910.0 };
            double[] sampleWeights = { 18.5, 22.0, 14.2, 19.8, 16.4, 21.5 };
            string[] sampleFuel = { "28.4", "31.2", "26.5", "29.0", "27.8", "32.1" };

            int added = 0;

            for (int i = 0; i < sampleDrivers.Length; i++)
            {
                if (count >= capacity)
                {
                    break;
                }

                tripIds[count] = nextId;
                drivers[count] = Normalize(sampleDrivers[i]);
                vehicles[count] = Normalize(sampleVehicles[i]);
                origins[count] = Normalize(sampleOrigins[i]);
                destinationIds[count] = activeCodes[i % activeCount];
                tripDates[count] = sampleDates[i];
                distances[count] = sampleDistances[i];
                cargoWeights[count] = sampleWeights[i];
                fuelConsumptions[count] = sampleFuel[i];

                nextId++;
                count++;
                added++;
            }

            System.Console.WriteLine($"Довідник містить позицій: {destCount}. Додано тестових рейсів: {added}. Усього рейсів: {count}.");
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
            string role,
            int[] tripIds,
            double[] distances,
            string[] fuelConsumptions,
            int count)
        {
            if (role != "адміністратор")
            {
                System.Console.WriteLine("Доступ заборонено: перегляд підсумків доступний лише адміністратору.");
                return;
            }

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
            string role,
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
            int[] destIds,
            string[] destNames,
            bool[] destActive,
            int destCount)
        {
            if (role != "адміністратор")
            {
                System.Console.WriteLine("Доступ заборонено: редагувати рейси може лише адміністратор.");
                return;
            }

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
                count,
                destIds,
                destNames,
                destCount);

            System.Console.WriteLine();
            int targetId = ReadInt("Введіть номер рейсу для редагування: ", 1, 1000000);
            int index = FindIndexByTripId(tripIds, count, targetId);

            if (index < 0)
            {
                System.Console.WriteLine($"Рейс із номером {targetId} не знайдено.");
                return;
            }

            System.Console.WriteLine($"Редагування рейсу №{tripIds[index]} (порожній Enter залишає поточне значення):");

            drivers[index] = ReadOptionalPersonName($"Водій [{drivers[index]}]: ", drivers[index]);
            vehicles[index] = ReadOptionalVehicleName($"Автомобіль [{vehicles[index]}]: ", vehicles[index]);
            origins[index] = ReadOptionalPlaceName($"Пункт відправлення [{origins[index]}]: ", origins[index]);

            string currentDestName = GetDestinationNameById(destIds, destNames, destCount, destinationIds[index]);
            destinationIds[index] = ReadOptionalDestinationId(
                $"Пункт призначення [{currentDestName}, код {destinationIds[index]}]: ",
                destinationIds[index],
                destIds,
                destNames,
                destActive,
                destCount);

            string currentDateStr = tripDates[index].ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);
            tripDates[index] = ReadOptionalDate($"Дата рейсу [{currentDateStr}] (dd.MM.yyyy): ", tripDates[index]);
            distances[index] = ReadOptionalDouble($"Відстань, км [{distances[index]:F1}]: ", distances[index], 0.1, 20000.0);
            cargoWeights[index] = ReadOptionalDouble($"Вага вантажу, т [{cargoWeights[index]:F1}]: ", cargoWeights[index], 0.0, 5000.0);
            fuelConsumptions[index] = ReadOptionalFuelConsumption($"Витрата пального [{fuelConsumptions[index]}]: ", fuelConsumptions[index]);

            System.Console.WriteLine($"Рейс №{tripIds[index]} успішно оновлено.");
        }

        static int ReadOptionalDestinationId(
            string prompt,
            int currentValue,
            int[] destIds,
            string[] destNames,
            bool[] destActive,
            int destCount)
        {
            if (!HasActiveDestinations(destActive, destCount))
            {
                System.Console.WriteLine("Активних пунктів у довіднику немає, лишається поточний.");
                return currentValue;
            }

            PrintDestinationsTable(destIds, destNames, destActive, destCount, true);

            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();

                if (string.IsNullOrWhiteSpace(raw))
                {
                    return currentValue;
                }

                if (!int.TryParse(raw.Trim(), out int code))
                {
                    System.Console.WriteLine("Помилка: введіть цілий код пункту або натисніть Enter.");
                    continue;
                }

                int index = FindDestinationIndexById(destIds, destCount, code);
                if (index < 0 || !destActive[index])
                {
                    System.Console.WriteLine("Помилка: оберіть код активного пункту зі списку або натисніть Enter.");
                    continue;
                }

                return code;
            }
        }

        static void DeleteTripRecord(
            string role,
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
            int[] destIds,
            string[] destNames,
            int destCount)
        {
            if (role != "адміністратор")
            {
                System.Console.WriteLine("Доступ заборонено: видаляти рейси може лише адміністратор.");
                return;
            }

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
                count,
                destIds,
                destNames,
                destCount);

            System.Console.WriteLine();
            int targetId = ReadInt("Введіть номер рейсу для видалення: ", 1, 1000000);
            int index = FindIndexByTripId(tripIds, count, targetId);

            if (index < 0)
            {
                System.Console.WriteLine($"Рейс із номером {targetId} не знайдено.");
                return;
            }

            string destName = GetDestinationNameById(destIds, destNames, destCount, destinationIds[index]);
            System.Console.WriteLine($"Вибрано рейс №{tripIds[index]}: {drivers[index]}, {vehicles[index]}, {origins[index]} -> {destName}.");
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
            int count,
            int[] destIds,
            string[] destNames,
            int destCount)
        {
            if (count == 0)
            {
                System.Console.WriteLine("Сховище порожнє. Шукати нічого.");
                return;
            }

            System.Console.WriteLine("Оберіть спосіб пошуку:");
            System.Console.WriteLine("1 — За всіма текстовими полями (водій, авто, пункт відправлення, пункт призначення)");
            System.Console.WriteLine("2 — За діапазоном числового поля (відстань або вага вантажу)");
            int mode = ReadInt("Ваш вибір: ", 1, 2);
            System.Console.WriteLine();

            if (mode == 1)
            {
                System.Console.WriteLine("Оберіть режим збігу:");
                System.Console.WriteLine("1 — Будь-де в рядку");
                System.Console.WriteLine("2 — Тільки з початку значення");
                int matchMode = ReadInt("Ваш вибір: ", 1, 2);
                System.Console.WriteLine();

                string query = ReadNormalizedNonEmpty("Введіть текст для пошуку: ");
                SearchByAllTextFields(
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
                    destIds,
                    destNames,
                    destCount,
                    query,
                    matchMode == 2);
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
                    destIds,
                    destNames,
                    destCount,
                    minVal,
                    maxVal);
            }
        }

        static bool TextMatches(string fieldValue, string normalizedLowerQuery, bool startsWithOnly)
        {
            string normalizedField = Normalize(fieldValue).ToLowerInvariant();
            if (startsWithOnly)
            {
                return normalizedField.StartsWith(normalizedLowerQuery, System.StringComparison.Ordinal);
            }

            return normalizedField.Contains(normalizedLowerQuery, System.StringComparison.Ordinal);
        }

        static void SearchByAllTextFields(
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
            int[] destIds,
            string[] destNames,
            int destCount,
            string query,
            bool startsWithOnly)
        {
            string cleanQuery = Normalize(query);
            string normalizedLowerQuery = cleanQuery.ToLowerInvariant();
            int foundCount = 0;

            for (int i = 0; i < count; i++)
            {
                string destName = GetDestinationNameById(destIds, destNames, destCount, destinationIds[i]);
                bool matchDriver = TextMatches(drivers[i], normalizedLowerQuery, startsWithOnly);
                bool matchVehicle = TextMatches(vehicles[i], normalizedLowerQuery, startsWithOnly);
                bool matchOrigin = TextMatches(origins[i], normalizedLowerQuery, startsWithOnly);
                bool matchDestination = TextMatches(destName, normalizedLowerQuery, startsWithOnly);

                if (matchDriver || matchVehicle || matchOrigin || matchDestination)
                {
                    if (foundCount == 0)
                    {
                        PrintSearchTableHeader();
                    }

                    System.Text.StringBuilder matchedFields = new System.Text.StringBuilder();
                    AppendMatchedField(matchedFields, matchDriver, "Водій");
                    AppendMatchedField(matchedFields, matchVehicle, "Авто");
                    AppendMatchedField(matchedFields, matchOrigin, "Відправлення");
                    AppendMatchedField(matchedFields, matchDestination, "Призначення");

                    PrintSearchTripRow(
                        tripIds[i],
                        drivers[i],
                        vehicles[i],
                        origins[i],
                        destName,
                        tripDates[i],
                        distances[i],
                        cargoWeights[i],
                        fuelConsumptions[i],
                        matchedFields.ToString());
                    foundCount++;
                }
            }

            string modeLabel = startsWithOnly ? "з початку значення" : "будь-де в рядку";
            if (foundCount == 0)
            {
                System.Console.WriteLine($"За запитом «{cleanQuery}» (режим: {modeLabel}) нічого не знайдено.");
                return;
            }

            System.Console.WriteLine(new string('-', 136));
            System.Console.WriteLine($"Знайдено записів: {foundCount} (режим: {modeLabel}).");
        }

        static void AppendMatchedField(System.Text.StringBuilder builder, bool isMatch, string label)
        {
            if (!isMatch)
            {
                return;
            }

            if (builder.Length > 0)
            {
                builder.Append(", ");
            }

            builder.Append(label);
        }

        static void PrintSearchTableHeader()
        {
            System.Console.WriteLine($"{"№",4} | {Fit("Водій", 16)} | {Fit("Авто", 13)} | {Fit("Відправлення", 13)} | {Fit("Призначення", 15)} | {"Дата",10} | {"Км",7} | {"Тонн",6} | {"Витрата",8} | {Fit("Збіг у полі", 24)}");
            System.Console.WriteLine(new string('-', 136));
        }

        static void PrintSearchTripRow(
            int tripId,
            string driver,
            string vehicle,
            string origin,
            string destinationName,
            System.DateTime tripDate,
            double distance,
            double cargoWeight,
            string fuelConsumption,
            string matchedFields)
        {
            string dateStr = tripDate.ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);
            System.Console.WriteLine($"{tripId,4} | {Fit(driver, 16)} | {Fit(vehicle, 13)} | {Fit(origin, 13)} | {Fit(destinationName, 15)} | {dateStr,10} | {distance,7:F1} | {cargoWeight,6:F1} | {Fit(fuelConsumption, 8)} | {Fit(matchedFields, 24)}");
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
            int[] destIds,
            string[] destNames,
            int destCount,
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

                    string destName = GetDestinationNameById(destIds, destNames, destCount, destinationIds[i]);
                    PrintTripRow(
                        tripIds[i],
                        drivers[i],
                        vehicles[i],
                        origins[i],
                        destName,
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

            System.Console.WriteLine(new string('-', 109));
            System.Console.WriteLine($"Знайдено записів: {foundCount}.");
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
            System.Console.WriteLine($"{"№",4} | {Fit("Водій", 16)} | {Fit("Авто", 13)} | {Fit("Відправлення", 13)} | {Fit("Призначення", 15)} | {"Дата",10} | {"Км",7} | {"Тонн",6} | {"Витрата",8}");
            System.Console.WriteLine(new string('-', 109));
        }

        static void PrintTripRow(
            int tripId,
            string driver,
            string vehicle,
            string origin,
            string destinationName,
            System.DateTime tripDate,
            double distance,
            double cargoWeight,
            string fuelConsumption)
        {
            string dateStr = tripDate.ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);
            System.Console.WriteLine($"{tripId,4} | {Fit(driver, 16)} | {Fit(vehicle, 13)} | {Fit(origin, 13)} | {Fit(destinationName, 15)} | {dateStr,10} | {distance,7:F1} | {cargoWeight,6:F1} | {Fit(fuelConsumption, 8)}");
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
            int count,
            int[] destIds,
            string[] destNames,
            int destCount)
        {
            if (count == 0)
            {
                System.Console.WriteLine("Сховище порожнє. Немає жодного рейсу для відображення.");
                return;
            }

            PrintTableHeader();

            for (int i = 0; i < count; i++)
            {
                string destName = GetDestinationNameById(destIds, destNames, destCount, destinationIds[i]);
                PrintTripRow(
                    tripIds[i],
                    drivers[i],
                    vehicles[i],
                    origins[i],
                    destName,
                    tripDates[i],
                    distances[i],
                    cargoWeights[i],
                    fuelConsumptions[i]);
            }

            System.Console.WriteLine(new string('-', 109));
            double avgFuel = CalculateAverageFuelPer100Km(fuelConsumptions, count);
            System.Console.WriteLine($"Усього записів: {count}. Середня витрата пального на 100 км по автопарку: {avgFuel:F2} л/100 км");
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();
                string value = Normalize(raw).ToLowerInvariant();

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

        static string ReadNormalizedNonEmpty(string prompt)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();
                string value = Normalize(raw);

                if (value.Length == 0)
                {
                    System.Console.WriteLine("Помилка: рядок не може бути порожнім.");
                    continue;
                }

                return value;
            }
        }

        static string ReadPersonName(string prompt)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();
                string value = Normalize(raw);

                if (!IsValidPersonName(value))
                {
                    System.Console.WriteLine("Помилка: прізвище та ініціали мають містити щонайменше 2 літери та складатися лише з літер, пробілів, дефісів, апострофів і крапок.");
                    continue;
                }

                return value;
            }
        }

        static string ReadPlaceName(string prompt)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();
                string value = Normalize(raw);

                if (!IsValidPlaceName(value))
                {
                    System.Console.WriteLine("Помилка: назва пункту має містити щонайменше 2 літери та складатися лише з літер, пробілів, дефісів і апострофів (без цифр і службових символів).");
                    continue;
                }

                return value;
            }
        }

        static string ReadVehicleName(string prompt)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();
                string value = Normalize(raw);

                if (!IsValidVehicleName(value))
                {
                    System.Console.WriteLine("Помилка: назва автомобіля має містити щонайменше 2 літери та складатися лише з літер, цифр, пробілів і дефісів.");
                    continue;
                }

                return value;
            }
        }

        static string ReadOptionalPersonName(string prompt, string currentValue)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();

                if (string.IsNullOrEmpty(raw))
                {
                    return currentValue;
                }

                string value = Normalize(raw);
                if (!IsValidPersonName(value))
                {
                    System.Console.WriteLine("Помилка: прізвище та ініціали мають містити щонайменше 2 літери та складатися лише з літер, пробілів, дефісів, апострофів і крапок.");
                    continue;
                }

                return value;
            }
        }

        static string ReadOptionalPlaceName(string prompt, string currentValue)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();

                if (string.IsNullOrEmpty(raw))
                {
                    return currentValue;
                }

                string value = Normalize(raw);
                if (!IsValidPlaceName(value))
                {
                    System.Console.WriteLine("Помилка: назва пункту має містити щонайменше 2 літери та складатися лише з літер, пробілів, дефісів і апострофів.");
                    continue;
                }

                return value;
            }
        }

        static string ReadOptionalVehicleName(string prompt, string currentValue)
        {
            while (true)
            {
                System.Console.Write(prompt);
                string? raw = System.Console.ReadLine();

                if (string.IsNullOrEmpty(raw))
                {
                    return currentValue;
                }

                string value = Normalize(raw);
                if (!IsValidVehicleName(value))
                {
                    System.Console.WriteLine("Помилка: назва автомобіля має містити щонайменше 2 літери та складатися лише з літер, цифр, пробілів і дефісів.");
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