using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace VetClinic
{
    internal class Program
    {
        // Сталі ціни, місткість сховищ та роздільник формату CSV (усі правила з 7–16 лабораторних збережено)
        const double ConsultationFee = 300.0; // вартість консультації, грн
        const double MedicinePerKg = 12.5;    // вартість ліків за 1 кг ваги, грн
        const int Capacity = 100;             // максимальна кількість записів прийомів
        const int CatCapacity = 20;           // максимальна кількість позицій у довіднику видів
        const int UserCapacity = 50;          // максимальна кількість облікових записів користувачів
        const string CsvSeparator = ";";      // роздільник стовпців у CSV
        const char CsvSeparatorChar = ';';

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine($"Папка збереження даних: {AppDomain.CurrentDomain.BaseDirectory}");
            Console.WriteLine($"  Користувачі: {PathTo("users.txt")}");
            Console.WriteLine($"  Довідник:    {PathTo("categories.txt")}");
            Console.WriteLine($"  Записи:      {PathTo("records.txt")}");
            Console.WriteLine($"  Файл CSV:    {PathTo("records.csv")}");
            Console.WriteLine();

            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };

            int[] userIds = new int[UserCapacity];
            string[] logins = new string[UserCapacity];
            int[] passwordHashes = new int[UserCapacity];
            string[] fullNames = new string[UserCapacity];
            string[] roles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;

            int[] catIds = new int[CatCapacity];
            string[] catNames = new string[CatCapacity];
            bool[] catActive = new bool[CatCapacity];
            int catCount = 0;
            int nextCatId = 1;

            int[] ids = new int[Capacity];
            string[] petNames = new string[Capacity];
            int[] speciesIds = new int[Capacity];
            int[] ages = new int[Capacity];
            string[] ownerLastNames = new string[Capacity];
            DateTime[] visitDates = new DateTime[Capacity];
            string[] diagnoses = new string[Capacity];
            double[] costs = new double[Capacity];
            int count = 0;
            int nextId = 1;

            bool hasUnsavedChanges = false;

            LoadAllData(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId,
                        catIds, catNames, catActive, ref catCount, ref nextCatId,
                        ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                        ref count, ref nextId, ref hasUnsavedChanges);

            EnsureDefaultAdmin(userIds, logins, passwordHashes, fullNames, roles, userActive,
                               ref userCount, ref nextUserId, ref hasUnsavedChanges);
            Console.WriteLine();

            bool appRunning = true;
            while (appRunning)
            {
                int currentUserIndex = AuthenticateUser(userIds, logins, passwordHashes, fullNames, roles, userActive,
                                                        ref userCount, ref nextUserId, ref hasUnsavedChanges);
                if (currentUserIndex == -1)
                {
                    ConfirmSaveBeforeExit(userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                                          catIds, catNames, catActive, catCount,
                                          ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                          count, ref hasUnsavedChanges);
                    break;
                }

                bool sessionActive = true;
                while (sessionActive)
                {
                    string currentLogin = logins[currentUserIndex];
                    string currentRole = roles[currentUserIndex];

                    ShowMenu(currentLogin, currentRole, hasUnsavedChanges);
                    string choice = (Console.ReadLine() ?? "").Trim();
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            PrintAllVisits(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                           count, catIds, catNames, catCount);
                            Pause();
                            break;
                        case "2":
                            AddVisit(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                     ref count, ref nextId, catIds, catNames, catActive, catCount, currentRole,
                                     ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "3":
                            SearchVisits(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                         count, catIds, catNames, catCount);
                            Pause();
                            break;
                        case "4":
                            EditVisit(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                      count, catIds, catNames, catActive, catCount, currentRole,
                                      ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "5":
                            DeleteVisit(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                        ref count, currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "6":
                            ShowPivotTable(speciesIds, visitDates, costs, count, catIds, catNames, catActive, catCount);
                            Pause();
                            break;
                        case "7":
                            SaveAllDataFromMenu(userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                                                catIds, catNames, catActive, catCount,
                                                ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                                count, currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "8":
                            LoadAllDataFromMenu(userIds, logins, passwordHashes, fullNames, roles, userActive,
                                                ref userCount, ref nextUserId,
                                                catIds, catNames, catActive, ref catCount, ref nextCatId,
                                                ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                                ref count, ref nextId, currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "9":
                            CsvExchangeMenu(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                            ref count, ref nextId, catIds, catCount, currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "10":
                            ManageSpeciesCatalog(catIds, catNames, catActive, ref catCount, ref nextCatId, currentRole,
                                                 ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "11":
                            ShowSummary(ids, speciesIds, costs, count, catIds, catNames, catCount);
                            Pause();
                            break;
                        case "12":
                            SeedVisits(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                       ref count, ref nextId, catIds, catNames, catActive, ref catCount, ref nextCatId,
                                       currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "13":
                            RunEncodingExperiment();
                            Pause();
                            break;
                        case "14":
                            ChangePassword(logins[currentUserIndex], passwordHashes, currentUserIndex,
                                           ref hasUnsavedChanges);
                            Pause();
                            break;
                        case "15": ShowAbout(); Pause(); break;
                        case "16": ShowCostTable(currentRole); Pause(); break;
                        case "17": ShowVisitsTable(catNames, catCount, days, currentRole); Pause(); break;
                        case "18":
                            sessionActive = false;
                            Console.Clear();
                            break;
                        case "0":
                            ConfirmSaveBeforeExit(userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                                                  catIds, catNames, catActive, catCount,
                                                  ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                                  count, ref hasUnsavedChanges);
                            sessionActive = false;
                            appRunning = false;
                            break;
                        default:
                            ShowUnknownChoice();
                            Pause();
                            break;
                    }
                }
            }

            Console.WriteLine("До побачення.");
        }

        // Формує повний шлях до файлу поруч із виконуваним файлом програми
        static string PathTo(string name)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name);
        }

        // Підменю пункту 9: експорт у CSV або імпорт із CSV
        static void CsvExchangeMenu(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            ref int count,
            ref int nextId,
            int[] catIds,
            int catCount,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Доступ заборонено: обмін даними CSV доступний лише адміністратору.");
                return;
            }

            Console.WriteLine("=== Обмін даними у форматі CSV ===");
            Console.WriteLine("1 — експортувати записи у records.csv");
            Console.WriteLine("2 — імпортувати записи з records.csv");
            int action = ReadInt("Оберіть дію", 1, 2);
            Console.WriteLine();

            if (action == 1)
            {
                ExportCsv(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                          count, currentRole);
            }
            else
            {
                ImportCsv(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                          ref count, ref nextId, catIds, catCount, currentRole, ref hasUnsavedChanges);
            }
        }

        // Екранує значення поля для CSV: спершу подвоює лапки, потім огортає у лапки,
        // якщо значення містить роздільник CsvSeparator, лапки або перенесення рядка
        static string EscapeCsv(string value)
        {
            if (value == null)
            {
                return "";
            }

            bool needQuotes = value.Contains(CsvSeparator)
                              || value.Contains("\"")
                              || value.Contains("\n")
                              || value.Contains("\r");

            if (!needQuotes)
            {
                return value;
            }

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        // Розбирає рядок CSV на масив полів із підтримкою значень у подвійних лапках
        static bool TrySplitCsvLine(string line, char separator, out string[] fields, out int fieldCount)
        {
            fields = new string[16];
            fieldCount = 0;

            bool inQuotes = false;
            string current = "";

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            current += '"';
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        current += c;
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == separator)
                    {
                        if (fieldCount < fields.Length)
                        {
                            fields[fieldCount] = current;
                        }
                        fieldCount++;
                        current = "";
                    }
                    else
                    {
                        current += c;
                    }
                }
            }

            if (fieldCount < fields.Length)
            {
                fields[fieldCount] = current;
            }
            fieldCount++;

            return !inQuotes;
        }

        // Вивантажує записи прийомів у файл records.csv
        static void ExportCsv(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            int count,
            string currentRole)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Доступ заборонено: експорт у CSV доступний лише адміністратору.");
                return;
            }

            string path = PathTo("records.csv");
            string[] lines = new string[count + 1];

            lines[0] = string.Join(CsvSeparator, new string[]
            {
                "Номер", "Кличка", "Код виду", "Вік", "Власник", "Дата", "Діагноз", "Вартість"
            });

            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(CsvSeparator, new string[]
                {
                    ids[i].ToString(CultureInfo.InvariantCulture),
                    EscapeCsv(petNames[i]),
                    speciesIds[i].ToString(CultureInfo.InvariantCulture),
                    ages[i].ToString(CultureInfo.InvariantCulture),
                    EscapeCsv(ownerLastNames[i]),
                    visitDates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                    EscapeCsv(diagnoses[i]),
                    costs[i].ToString("F2", CultureInfo.InvariantCulture)
                });
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено записів у CSV: {count}.");
                Console.WriteLine($"Файл: {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка: папку для збереження CSV-файлу не знайдено.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав доступу для запису у файл records.csv.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося записати CSV-файл: {ex.Message}");
                Console.WriteLine("Можливо, файл records.csv зараз відкритий в Excel або іншій програмі.");
            }
        }

        // Рівень А + Рівень Б: імпорт із CSV із вибором поведінки (додати або замінити),
        // окремими гілками винятків, контролем переповнення місткості та детальним звітом
        static void ImportCsv(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            ref int count,
            ref int nextId,
            int[] catIds,
            int catCount,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Доступ заборонено: імпорт із CSV доступний лише адміністратору.");
                return;
            }

            Console.WriteLine("Режим імпорту:");
            Console.WriteLine("1 — додати прочитані записи до наявних у сховищі");
            Console.WriteLine("2 — замінити наявні записи даними з CSV-файлу");
            int importMode = ReadInt("Оберіть режим імпорту", 1, 2);
            bool replaceMode = (importMode == 2);
            Console.WriteLine();

            string path = PathTo("records.csv");
            string[] lines;

            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Помилка: файл {path} не знайдено.");
                return;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка: папку з CSV-файлом не знайдено.");
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав доступу для читання файлу records.csv.");
                return;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося прочитати CSV-файл: {ex.Message}");
                Console.WriteLine("Можливо, файл records.csv зараз відкритий в іншій програмі.");
                return;
            }

            // У режимі заміни спочатку очищаємо поточні записи в пам'яті
            if (replaceMode)
            {
                count = 0;
                nextId = 1;
            }

            int totalRead = 0;
            int accepted = 0;
            int rejected = 0;
            int overflowSkipped = 0;
            string[] rejectReasons = new string[300];
            int rejectReasonCount = 0;

            bool firstNonEmptyChecked = false;

            for (int i = 0; i < lines.Length; i++)
            {
                int lineNumber = i + 1;
                string rawLine = lines[i];

                if (rawLine.Trim().Length == 0)
                {
                    continue;
                }

                bool quotesClosed = TrySplitCsvLine(rawLine, CsvSeparatorChar, out string[] parts, out int fieldCount);

                // Якщо перше поле першого непорожнього рядка не є числом — це заголовок, пропускаємо його
                if (!firstNonEmptyChecked)
                {
                    firstNonEmptyChecked = true;
                    if (fieldCount > 0 && !int.TryParse(parts[0].Trim(), out _))
                    {
                        continue;
                    }
                }

                totalRead++;

                if (!quotesClosed)
                {
                    rejected++;
                    if (rejectReasonCount < rejectReasons.Length)
                    {
                        rejectReasons[rejectReasonCount++] = $"рядок {lineNumber}: незакриті подвійні лапки";
                    }
                    continue;
                }

                if (fieldCount != 8)
                {
                    rejected++;
                    if (rejectReasonCount < rejectReasons.Length)
                    {
                        rejectReasons[rejectReasonCount++] = $"рядок {lineNumber}: полів {fieldCount} замість 8";
                    }
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int id) || id <= 0)
                {
                    rejected++;
                    if (rejectReasonCount < rejectReasons.Length)
                    {
                        rejectReasons[rejectReasonCount++] = $"рядок {lineNumber}: «{parts[0].Trim()}» не є додатним цілим числом (номер картки)";
                    }
                    continue;
                }

                string petName = Normalize(parts[1]);
                if (!LooksLikeName(petName))
                {
                    rejected++;
                    if (rejectReasonCount < rejectReasons.Length)
                    {
                        rejectReasons[rejectReasonCount++] = $"рядок {lineNumber}: некоректна кличка тварини «{parts[1].Trim()}»";
                    }
                    continue;
                }

                if (!int.TryParse(parts[2].Trim(), out int speciesId) || speciesId <= 0)
                {
                    rejected++;
                    if (rejectReasonCount < rejectReasons.Length)
                    {
                        rejectReasons[rejectReasonCount++] = $"рядок {lineNumber}: «{parts[2].Trim()}» не є числом (код виду)";
                    }
                    continue;
                }

                if (catCount > 0 && FindCategoryIndexById(catIds, catCount, speciesId) == -1)
                {
                    rejected++;
                    if (rejectReasonCount < rejectReasons.Length)
                    {
                        rejectReasons[rejectReasonCount++] = $"рядок {lineNumber}: код виду {speciesId} відсутній у довіднику";
                    }
                    continue;
                }

                if (!int.TryParse(parts[3].Trim(), out int age) || age < 0 || age > 40)
                {
                    rejected++;
                    if (rejectReasonCount < rejectReasons.Length)
                    {
                        rejectReasons[rejectReasonCount++] = $"рядок {lineNumber}: некоректний вік «{parts[3].Trim()}» (допустимо 0..40)";
                    }
                    continue;
                }

                string ownerLastName = Normalize(parts[4]);
                if (!LooksLikeName(ownerLastName))
                {
                    rejected++;
                    if (rejectReasonCount < rejectReasons.Length)
                    {
                        rejectReasons[rejectReasonCount++] = $"рядок {lineNumber}: некоректне прізвище власника «{parts[4].Trim()}»";
                    }
                    continue;
                }

                if (!DateTime.TryParseExact(parts[5].Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                                            DateTimeStyles.None, out DateTime visitDate)
                    || visitDate.Year < 2000 || visitDate.Year > 2100)
                {
                    rejected++;
                    if (rejectReasonCount < rejectReasons.Length)
                    {
                        rejectReasons[rejectReasonCount++] = $"рядок {lineNumber}: дата «{parts[5].Trim()}» не існує або не відповідає формату дд.мм.рррр";
                    }
                    continue;
                }

                string diagnosis = Normalize(parts[6]);
                if (!LooksLikeDiagnosis(diagnosis))
                {
                    rejected++;
                    if (rejectReasonCount < rejectReasons.Length)
                    {
                        rejectReasons[rejectReasonCount++] = $"рядок {lineNumber}: некоректний діагноз «{parts[6].Trim()}»";
                    }
                    continue;
                }

                string costToken = parts[7].Trim().Replace(',', '.');
                if (!double.TryParse(costToken, NumberStyles.Float, CultureInfo.InvariantCulture, out double cost)
                    || double.IsNaN(cost) || cost < 0 || cost > 100000)
                {
                    rejected++;
                    if (rejectReasonCount < rejectReasons.Length)
                    {
                        rejectReasons[rejectReasonCount++] = $"рядок {lineNumber}: «{parts[7].Trim()}» не є коректною вартістю";
                    }
                    continue;
                }

                // Перевірка на переповнення місткості сховища (Capacity = 100)
                if (count == Capacity)
                {
                    overflowSkipped++;
                    rejected++;
                    if (rejectReasonCount < rejectReasons.Length)
                    {
                        rejectReasons[rejectReasonCount++] = $"рядок {lineNumber}: сховище заповнене (максимум {Capacity} записів), рядок залишився поза межами";
                    }
                    continue;
                }

                int assignedId = FindIndexById(ids, count, id) == -1 ? id : nextId;
                if (assignedId >= nextId)
                {
                    nextId = assignedId + 1;
                }

                ids[count] = assignedId;
                petNames[count] = petName;
                speciesIds[count] = speciesId;
                ages[count] = age;
                ownerLastNames[count] = ownerLastName;
                visitDates[count] = visitDate;
                diagnoses[count] = diagnosis;
                costs[count] = cost;

                count++;
                accepted++;
                hasUnsavedChanges = true;
            }

            if (replaceMode)
            {
                hasUnsavedChanges = true;
            }

            Console.WriteLine("=== Звіт про імпорт із CSV ===");
            Console.WriteLine($"Режим:                  {(replaceMode ? "заміна наявних записів" : "додавання до наявних записів")}");
            Console.WriteLine($"Прочитано рядків даних: {totalRead}");
            Console.WriteLine($"Прийнято:               {accepted}");
            Console.WriteLine($"Відкинуто:              {rejected}");

            if (overflowSkipped > 0)
            {
                Console.WriteLine($"Залишилося поза межами через заповнення сховища: {overflowSkipped}");
            }

            for (int r = 0; r < rejectReasonCount; r++)
            {
                Console.WriteLine($"  - {rejectReasons[r]}");
            }

            Console.WriteLine($"Усього записів у сховищі тепер: {count}.");
        }

        static void ConfirmSaveBeforeExit(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, int userCount,
            int[] catIds, string[] catNames, bool[] catActive, int catCount,
            int[] ids, string[] petNames, int[] speciesIds, int[] ages, string[] ownerLastNames, DateTime[] visitDates, string[] diagnoses, double[] costs, int count,
            ref bool hasUnsavedChanges)
        {
            if (!hasUnsavedChanges)
            {
                return;
            }

            Console.Write("Є незбережені зміни. Зберегти всі дані у файли перед виходом? (так/ні): ");
            string answer = Normalize(Console.ReadLine()).ToLower();
            Console.WriteLine();

            if (answer == "так")
            {
                SaveAllData(userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                            catIds, catNames, catActive, catCount,
                            ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs, count,
                            ref hasUnsavedChanges);
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Вихід без збереження змін.\n");
            }
        }

        static void SaveAllDataFromMenu(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, int userCount,
            int[] catIds, string[] catNames, bool[] catActive, int catCount,
            int[] ids, string[] petNames, int[] speciesIds, int[] ages, string[] ownerLastNames, DateTime[] visitDates, string[] diagnoses, double[] costs, int count,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Доступ заборонено: збереження даних доступне лише адміністратору.");
                return;
            }

            SaveAllData(userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                        catIds, catNames, catActive, catCount,
                        ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs, count,
                        ref hasUnsavedChanges);
        }

        static bool SaveAllData(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, int userCount,
            int[] catIds, string[] catNames, bool[] catActive, int catCount,
            int[] ids, string[] petNames, int[] speciesIds, int[] ages, string[] ownerLastNames, DateTime[] visitDates, string[] diagnoses, double[] costs, int count,
            ref bool hasUnsavedChanges)
        {
            bool usersOk = SaveUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, userCount);
            bool catsOk = SaveCategories(catIds, catNames, catActive, catCount);
            bool recordsOk = SaveRecords(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs, count);

            if (usersOk && catsOk && recordsOk)
            {
                hasUnsavedChanges = false;
                return true;
            }

            return false;
        }

        static void LoadAllDataFromMenu(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId,
            int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId,
            int[] ids, string[] petNames, int[] speciesIds, int[] ages, string[] ownerLastNames, DateTime[] visitDates, string[] diagnoses, double[] costs, ref int count, ref int nextId,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Доступ заборонено: завантаження даних доступне лише адміністратору.");
                return;
            }

            LoadAllData(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId,
                        catIds, catNames, catActive, ref catCount, ref nextCatId,
                        ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                        ref count, ref nextId, ref hasUnsavedChanges);

            EnsureDefaultAdmin(userIds, logins, passwordHashes, fullNames, roles, userActive,
                               ref userCount, ref nextUserId, ref hasUnsavedChanges);
        }

        static void LoadAllData(
            int[] userIds, string[] logins, int[] passwordHashes, string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId,
            int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId,
            int[] ids, string[] petNames, int[] speciesIds, int[] ages, string[] ownerLastNames, DateTime[] visitDates, string[] diagnoses, double[] costs, ref int count, ref int nextId,
            ref bool hasUnsavedChanges)
        {
            LoadUsers(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId);
            LoadCategories(catIds, catNames, catActive, ref catCount, ref nextCatId);
            LoadRecords(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                        ref count, ref nextId, catIds, catCount);
            hasUnsavedChanges = false;
        }

        static bool SaveUsers(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            int userCount)
        {
            string path = PathTo("users.txt");
            string[] lines = new string[userCount];

            for (int i = 0; i < userCount; i++)
            {
                lines[i] = userIds[i] + ";"
                    + logins[i] + ";"
                    + passwordHashes[i] + ";"
                    + fullNames[i] + ";"
                    + roles[i] + ";"
                    + (userActive[i] ? "1" : "0");
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів у users.txt: {userCount}.");
                return true;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка: папку для users.txt не знайдено.");
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на запис у users.txt.");
                return false;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка запису у файл users.txt: {ex.Message}");
                return false;
            }
        }

        static void LoadUsers(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            ref int userCount,
            ref int nextUserId)
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл users.txt не знайдено.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на читання users.txt.");
                return;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка читання файлу users.txt: {ex.Message}");
                return;
            }

            userCount = 0;
            int maxId = 0;
            int skipped = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (userCount == UserCapacity)
                {
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 6)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int id) || id <= 0)
                {
                    skipped++;
                    continue;
                }

                string login = Normalize(parts[1]);
                if (login.Length < 3 || login.Length > 20)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[2].Trim(), out int hash))
                {
                    skipped++;
                    continue;
                }

                string fullName = Normalize(parts[3]);
                if (!LooksLikeName(fullName))
                {
                    skipped++;
                    continue;
                }

                string role = Normalize(parts[4]);
                if (role != "адміністратор" && role != "користувач")
                {
                    skipped++;
                    continue;
                }

                string activeToken = parts[5].Trim().ToLower();
                bool active = (activeToken == "1" || activeToken == "true");

                userIds[userCount] = id;
                logins[userCount] = login;
                passwordHashes[userCount] = hash;
                fullNames[userCount] = fullName;
                roles[userCount] = role;
                userActive[userCount] = active;

                if (id > maxId)
                {
                    maxId = id;
                }

                userCount++;
            }

            nextUserId = maxId + 1;
            Console.WriteLine($"Завантажено користувачів із users.txt: {userCount}."
                + (skipped > 0 ? $" Пропущено рядків: {skipped}." : ""));
        }

        static bool SaveCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            string path = PathTo("categories.txt");
            string[] lines = new string[catCount];

            for (int i = 0; i < catCount; i++)
            {
                lines[i] = catIds[i] + ";"
                    + catNames[i] + ";"
                    + (catActive[i] ? "1" : "0");
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено позицій довідника у categories.txt: {catCount}.");
                return true;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка: папку для categories.txt не знайдено.");
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на запис у categories.txt.");
                return false;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка запису у файл categories.txt: {ex.Message}");
                return false;
            }
        }

        static void LoadCategories(
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            ref int catCount,
            ref int nextCatId)
        {
            string path = PathTo("categories.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл categories.txt не знайдено, довідник видів порожній.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на читання categories.txt.");
                return;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка читання файлу categories.txt: {ex.Message}");
                return;
            }

            catCount = 0;
            int maxId = 0;
            int skipped = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (catCount == CatCapacity)
                {
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int id) || id <= 0)
                {
                    skipped++;
                    continue;
                }

                string name = Normalize(parts[1]);
                if (!LooksLikeName(name))
                {
                    skipped++;
                    continue;
                }

                string activeToken = parts[2].Trim().ToLower();
                bool active = (activeToken == "1" || activeToken == "true");

                catIds[catCount] = id;
                catNames[catCount] = name;
                catActive[catCount] = active;

                if (id > maxId)
                {
                    maxId = id;
                }

                catCount++;
            }

            nextCatId = maxId + 1;
            Console.WriteLine($"Завантажено позицій довідника із categories.txt: {catCount}."
                + (skipped > 0 ? $" Пропущено рядків: {skipped}." : ""));
        }

        static bool SaveRecords(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            int count)
        {
            string path = PathTo("records.txt");
            string[] lines = new string[count];

            for (int i = 0; i < count; i++)
            {
                lines[i] = ids[i] + ";"
                    + petNames[i] + ";"
                    + speciesIds[i] + ";"
                    + ages[i] + ";"
                    + ownerLastNames[i] + ";"
                    + visitDates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + ";"
                    + diagnoses[i] + ";"
                    + costs[i].ToString(CultureInfo.InvariantCulture);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено записів прийомів у records.txt: {count}.");
                return true;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка: папку для records.txt не знайдено.");
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на запис у records.txt.");
                return false;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка запису у файл records.txt: {ex.Message}");
                return false;
            }
        }

        static void LoadRecords(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            ref int count,
            ref int nextId,
            int[] catIds,
            int catCount)
        {
            string path = PathTo("records.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл records.txt не знайдено, починаємо з порожнього сховища записів.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на читання records.txt.");
                return;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка читання файлу records.txt: {ex.Message}");
                return;
            }

            count = 0;
            int maxId = 0;
            int skipped = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (count == Capacity)
                {
                    Console.WriteLine("Увага: досягнуто максимальну місткість сховища (100 записів).");
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 8)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int id) || id <= 0)
                {
                    skipped++;
                    continue;
                }

                string petName = Normalize(parts[1]);
                if (!LooksLikeName(petName))
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[2].Trim(), out int speciesId) || speciesId <= 0)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[3].Trim(), out int age) || age < 0 || age > 40)
                {
                    skipped++;
                    continue;
                }

                string ownerLastName = Normalize(parts[4]);
                if (!LooksLikeName(ownerLastName))
                {
                    skipped++;
                    continue;
                }

                if (!DateTime.TryParseExact(parts[5].Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                                            DateTimeStyles.None, out DateTime visitDate))
                {
                    skipped++;
                    continue;
                }

                string diagnosis = Normalize(parts[6]);
                if (!LooksLikeDiagnosis(diagnosis))
                {
                    skipped++;
                    continue;
                }

                if (!double.TryParse(parts[7].Trim(), NumberStyles.Float,
                                     CultureInfo.InvariantCulture, out double cost)
                    || double.IsNaN(cost) || cost < 0)
                {
                    skipped++;
                    continue;
                }

                if (catCount > 0 && FindCategoryIndexById(catIds, catCount, speciesId) == -1)
                {
                    skipped++;
                    continue;
                }

                ids[count] = id;
                petNames[count] = petName;
                speciesIds[count] = speciesId;
                ages[count] = age;
                ownerLastNames[count] = ownerLastName;
                visitDates[count] = visitDate;
                diagnoses[count] = diagnosis;
                costs[count] = cost;

                if (id > maxId)
                {
                    maxId = id;
                }

                count++;
            }

            nextId = maxId + 1;
            Console.WriteLine($"Завантажено записів із records.txt: {count}."
                + (skipped > 0 ? $" Пропущено пошкоджених рядків: {skipped}." : ""));
        }

        static bool IsAdmin(string role)
        {
            return role == "адміністратор";
        }

        static void EnsureDefaultAdmin(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            ref int userCount,
            ref int nextUserId,
            ref bool hasUnsavedChanges)
        {
            if (userCount > 0)
            {
                return;
            }

            userIds[userCount] = nextUserId;
            logins[userCount] = "admin";
            passwordHashes[userCount] = PasswordHash("admin");
            fullNames[userCount] = "Головний адміністратор";
            roles[userCount] = "адміністратор";
            userActive[userCount] = true;

            userCount++;
            nextUserId++;
            hasUnsavedChanges = true;

            Console.WriteLine("Створено першого адміністратора за замовчуванням (логін: admin, пароль: admin).");
        }

        static int AuthenticateUser(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            ref int userCount,
            ref int nextUserId,
            ref bool hasUnsavedChanges)
        {
            while (true)
            {
                Console.WriteLine("=== Ветеринарна клініка: вхід у систему ===");
                Console.WriteLine("1 — увійти");
                Console.WriteLine("2 — зареєструватися");
                Console.WriteLine("0 — вихід із програми");
                Console.Write("Ваш вибір: ");
                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                if (choice == "1")
                {
                    int userIndex = LoginUser(logins, passwordHashes, fullNames, roles, userActive, userCount);
                    if (userIndex >= 0)
                    {
                        Console.Clear();
                        return userIndex;
                    }
                    Pause();
                }
                else if (choice == "2")
                {
                    RegisterUser(userIds, logins, passwordHashes, fullNames, roles, userActive,
                                 ref userCount, ref nextUserId, ref hasUnsavedChanges);
                    Pause();
                }
                else if (choice == "0")
                {
                    return -1;
                }
                else
                {
                    ShowUnknownChoice();
                    Pause();
                }
            }
        }

        static int LoginUser(
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            int userCount)
        {
            Console.WriteLine("=== Вхід ===");
            string login = ReadNonEmptyText("Логін: ");
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)
                    && passwordHashes[i] == hash
                    && userActive[i])
                {
                    Console.WriteLine($"\nВітаємо, {fullNames[i]} ({roles[i]})!");
                    return i;
                }
            }

            Console.WriteLine("\nНеправильний логін або пароль.");
            return -1;
        }

        static bool RegisterUser(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            ref int userCount,
            ref int nextUserId,
            ref bool hasUnsavedChanges)
        {
            if (userCount == UserCapacity)
            {
                Console.WriteLine("Сховище користувачів заповнене.");
                return false;
            }

            Console.WriteLine("=== Реєстрація нового користувача ===");
            string login = ReadLoginText("Логін (3-20 символів, латиниця або цифри): ", 3, 20);

            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Помилка: такий логін уже зайнятий.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль (не менше 4 символів): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Помилка: пароль закороткий (потрібно щонайменше 4 символи).");
                return false;
            }

            string fullName = ReadNameText("Прізвище та ім'я: ", 3, 40);

            userIds[userCount] = nextUserId;
            logins[userCount] = login;
            passwordHashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;

            userCount++;
            nextUserId++;
            hasUnsavedChanges = true;

            Console.WriteLine($"\nКористувача «{login}» успішно зареєстровано з роллю «користувач». Тепер увійдіть у систему.");
            return true;
        }

        static void ChangePassword(
            string currentLogin,
            int[] passwordHashes,
            int currentUserIndex,
            ref bool hasUnsavedChanges)
        {
            Console.WriteLine($"=== Зміна пароля ({currentLogin}) ===");
            string currentPassword = ReadPassword("Поточний пароль: ");

            if (PasswordHash(currentPassword) != passwordHashes[currentUserIndex])
            {
                Console.WriteLine("Помилка: поточний пароль введено неправильно.");
                return;
            }

            string newPassword1 = ReadPassword("Новий пароль (не менше 4 символів): ");
            if (newPassword1.Length < 4)
            {
                Console.WriteLine("Помилка: новий пароль закороткий (потрібно щонайменше 4 символи).");
                return;
            }

            string newPassword2 = ReadPassword("Повторіть новий пароль: ");
            if (newPassword1 != newPassword2)
            {
                Console.WriteLine("Помилка: нові паролі не збігаються.");
                return;
            }

            passwordHashes[currentUserIndex] = PasswordHash(newPassword1);
            hasUnsavedChanges = true;
            Console.WriteLine("Пароль успішно змінено.");
        }

        static string ReadLoginText(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());

                if (value.Length < minLength || value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: довжина логіна має бути від {minLength} до {maxLength} символів.");
                    continue;
                }

                bool valid = true;
                for (int i = 0; i < value.Length; i++)
                {
                    char c = value[i];
                    bool isAsciiLetter = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
                    bool isDigit = (c >= '0' && c <= '9');
                    if (!isAsciiLetter && !isDigit && c != '_' && c != '.' && c != '-')
                    {
                        valid = false;
                        break;
                    }
                }

                if (!valid)
                {
                    Console.WriteLine("Помилка: логін може містити лише латинські літери, цифри та символи '_', '.', '-'.");
                    continue;
                }

                return value;
            }
        }

        static void ShowMenu(string currentLogin, string currentRole, bool hasUnsavedChanges)
        {
            Console.WriteLine("=== Ветеринарна клініка ===");
            string unsavedMark = hasUnsavedChanges ? " [є незбережені зміни]" : "";
            Console.WriteLine($"Користувач: {currentLogin} ({currentRole}){unsavedMark}");
            Console.WriteLine("1 — показати всі записи");

            if (IsAdmin(currentRole))
            {
                Console.WriteLine("2 — додати запис");
            }

            Console.WriteLine("3 — знайти за умовою");

            if (IsAdmin(currentRole))
            {
                Console.WriteLine("4 — змінити запис");
                Console.WriteLine("5 — видалити запис");
            }

            Console.WriteLine("6 — зведена таблиця");

            if (IsAdmin(currentRole))
            {
                Console.WriteLine("7 — зберегти у файл (усі три сутності)");
                Console.WriteLine("8 — завантажити з файлу (усі три сутності)");
                Console.WriteLine("9 — обмін даними CSV (експорт / імпорт)");
                Console.WriteLine("10 — довідник видів тварин");
            }

            Console.WriteLine("11 — підсумки за записами");

            if (IsAdmin(currentRole))
            {
                Console.WriteLine("12 — заповнити тестовими записами");
            }

            Console.WriteLine("13 — дослід кодів символів (ASCII / Unicode / UTF-8)");
            Console.WriteLine("14 — змінити пароль");
            Console.WriteLine("15 — довідка про застосунок");

            if (IsAdmin(currentRole))
            {
                Console.WriteLine("16 — вартість прийому залежно від ваги тварини");
                Console.WriteLine("17 — прийоми за видами тварин і днями тижня");
            }

            Console.WriteLine("18 — вийти з облікового запису");
            Console.WriteLine("0 — вихід із програми");
            Console.Write("Ваш вибір: ");
        }

        static void ShowUnknownChoice()
        {
            Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }

                if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
        }

        static void RunEncodingExperiment()
        {
            Console.WriteLine("=== Дослід кодів символів (Unicode та UTF-8) ===");
            Console.Write("Введіть рядок для аналізу (латиниця, кирилиця, цифри, пробіли чи емодзі): ");
            string text = Console.ReadLine() ?? "";

            if (text.Length == 0)
            {
                Console.WriteLine("Рядок порожній, аналізувати нічого.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"№",4}  {"Символ",-10}  {"Код Unicode",13}  {"Байтів у UTF-8",15}");
            Console.WriteLine(new string('-', 48));

            int itemIndex = 1;
            for (int i = 0; i < text.Length; i++)
            {
                string symbolText;
                int unicodeCode;

                if (char.IsSurrogatePair(text, i))
                {
                    symbolText = text.Substring(i, 2);
                    unicodeCode = char.ConvertToUtf32(text, i);
                    i++;
                }
                else
                {
                    symbolText = text[i].ToString();
                    unicodeCode = (int)text[i];
                }

                int byteCount = Encoding.UTF8.GetByteCount(symbolText);
                string displaySymbol = symbolText == " " ? "[пробіл]" : symbolText;

                Console.WriteLine($"{itemIndex,4}  {displaySymbol,-10}  {unicodeCode,13}  {byteCount,15}");
                itemIndex++;
            }

            Console.WriteLine(new string('-', 48));
            Console.WriteLine($"Довжина рядка у символах (Length): {text.Length}");
            Console.WriteLine($"Розмір рядка у байтах (UTF-8):     {Encoding.UTF8.GetByteCount(text)} байт");
        }

        static string Normalize(string input)
        {
            if (input == null)
            {
                return "";
            }

            string result = input.Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }

            return result;
        }

        static string Fit(string value, int width)
        {
            if (width <= 0)
            {
                return "";
            }

            string text = value ?? "";
            if (text.Length <= width)
            {
                return text.PadRight(width);
            }

            if (width == 1)
            {
                return "…";
            }

            return text.Substring(0, width - 1) + "…";
        }

        static bool LooksLikeName(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 2)
            {
                return false;
            }

            int letterCount = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (c != ' ' && c != '-' && c != '\'' && c != '’')
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static bool LooksLikeDiagnosis(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 3)
            {
                return false;
            }

            int letterCount = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (!char.IsDigit(c) && c != ' ' && c != '-' && c != '\'' && c != '’'
                         && c != '.' && c != ',' && c != ';' && c != '"' && c != '(' && c != ')')
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static string ReadNameText(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());

                if (value.Length < minLength)
                {
                    Console.WriteLine($"Помилка: потрібно щонайменше {minLength} символи.");
                    continue;
                }

                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: не більше {maxLength} символів.");
                    continue;
                }

                if (!LooksLikeName(value))
                {
                    Console.WriteLine("Помилка: допускаються лише літери, пробіли, дефіс і апостроф (щонайменше 2 літери).");
                    continue;
                }

                return value;
            }
        }

        static string ReadDiagnosisText(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());

                if (value.Length < minLength)
                {
                    Console.WriteLine($"Помилка: потрібно щонайменше {minLength} символи.");
                    continue;
                }

                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: не більше {maxLength} символів.");
                    continue;
                }

                if (!LooksLikeDiagnosis(value))
                {
                    Console.WriteLine("Помилка: діагноз має містити щонайменше 2 літери та не може складатися лише з цифр або спецсимволів.");
                    continue;
                }

                return value;
            }
        }

        static int FindCategoryIndexById(int[] catIds, int catCount, int id)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id)
                {
                    return i;
                }
            }

            return -1;
        }

        static string GetCategoryName(int[] catIds, string[] catNames, int catCount, int id)
        {
            int index = FindCategoryIndexById(catIds, catCount, id);
            return index >= 0 ? catNames[index] : "(невідомий)";
        }

        static bool HasActiveCategory(bool[] catActive, int catCount)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    return true;
                }
            }

            return false;
        }

        static void PrintActiveSpeciesOptions(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            Console.WriteLine("Доступні види тварин:");
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    Console.WriteLine($"  {catIds[i]} — {catNames[i]}");
                }
            }
        }

        static int ReadActiveCategoryId(string prompt, int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(Console.ReadLine());

                if (!int.TryParse(text, out int id))
                {
                    Console.WriteLine("Помилка: потрібно ввести числовий код виду зі списку.");
                    continue;
                }

                int index = FindCategoryIndexById(catIds, catCount, id);
                if (index == -1)
                {
                    Console.WriteLine($"Помилка: виду з кодом №{id} не існує в довіднику.");
                    continue;
                }

                if (!catActive[index])
                {
                    Console.WriteLine($"Помилка: вид «{catNames[index]}» (код №{id}) вимкнений, оберіть активний вид.");
                    continue;
                }

                return id;
            }
        }

        static int ReadOptionalActiveCategoryId(
            string prompt,
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            int catCount,
            int currentId)
        {
            string currentName = GetCategoryName(catIds, catNames, catCount, currentId);

            while (true)
            {
                Console.Write($"{prompt} [{currentId} — {currentName}]: ");
                string text = Normalize(Console.ReadLine());

                if (text.Length == 0)
                {
                    return currentId;
                }

                if (!int.TryParse(text, out int id))
                {
                    Console.WriteLine("Помилка: потрібно ввести числовий код виду або натиснути Enter.");
                    continue;
                }

                int index = FindCategoryIndexById(catIds, catCount, id);
                if (index == -1)
                {
                    Console.WriteLine($"Помилка: виду з кодом №{id} не існує в довіднику.");
                    continue;
                }

                if (!catActive[index])
                {
                    Console.WriteLine($"Помилка: вид «{catNames[index]}» (код №{id}) вимкнений, оберіть активний вид.");
                    continue;
                }

                return id;
            }
        }

        static void ShowPivotTable(
            int[] speciesIds,
            DateTime[] visitDates,
            double[] costs,
            int count,
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            int catCount)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник видів порожній. Спочатку додайте види у пункті 10.");
                return;
            }

            if (count == 0)
            {
                Console.WriteLine("Записів прийомів поки немає, зведену таблицю будувати ні з чого.");
                return;
            }

            Console.WriteLine("=== Зведена таблиця «Вид тварини × Місяць» ===");
            Console.WriteLine("1 — кількість прийомів");
            Console.WriteLine("2 — сума вартості прийомів, грн");
            int mode = ReadInt("Оберіть режим відображення", 1, 2);
            bool sumMode = (mode == 2);
            Console.WriteLine();

            double[,] grid = BuildPivotGrid(speciesIds, visitDates, costs, count, catIds, catCount, sumMode);
            PrintPivotTable(grid, catNames, catActive, sumMode);
        }

        static double[,] BuildPivotGrid(
            int[] speciesIds,
            DateTime[] visitDates,
            double[] costs,
            int count,
            int[] catIds,
            int catCount,
            bool sumMode)
        {
            double[,] grid = new double[catCount, 12];

            for (int k = 0; k < count; k++)
            {
                int row = FindCategoryIndexById(catIds, catCount, speciesIds[k]);
                int col = visitDates[k].Month - 1;

                if (row >= 0 && col >= 0 && col < 12)
                {
                    grid[row, col] += sumMode ? costs[k] : 1;
                }
            }

            return grid;
        }

        static void PrintPivotTable(double[,] grid, string[] catNames, bool[] catActive, bool sumMode)
        {
            string[] months = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };

            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            int cellWidth = sumMode ? 8 : 6;
            int totalWidth = sumMode ? 10 : 8;
            int lineWidth = 14 + cellWidth * cols + totalWidth;

            Console.WriteLine(sumMode
                ? "Зведена таблиця: сума вартості прийомів за видами тварин і місяцями (грн)"
                : "Зведена таблиця: кількість прийомів за видами тварин і місяцями");
            Console.WriteLine();

            Console.Write("{0,-14}", "Вид");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{{0,{cellWidth}}}", months[c]);
            }
            Console.WriteLine($"{{0,{totalWidth}}}", "Усього");
            Console.WriteLine(new string('-', lineWidth));

            double[] colTotals = new double[cols];
            double sumOfRowTotals = 0;

            for (int r = 0; r < rows; r++)
            {
                double rowTotal = 0;
                string label = catActive[r] ? catNames[r] : $"{catNames[r]}*";
                Console.Write($"{Fit(label, 13)} ");

                for (int c = 0; c < cols; c++)
                {
                    double val = grid[r, c];
                    rowTotal += val;
                    colTotals[c] += val;

                    if (sumMode)
                    {
                        Console.Write($"{val,8:F2}");
                    }
                    else
                    {
                        Console.Write($"{val,6:F0}");
                    }
                }

                if (sumMode)
                {
                    Console.WriteLine($"{rowTotal,10:F2}");
                }
                else
                {
                    Console.WriteLine($"{rowTotal,8:F0}");
                }

                sumOfRowTotals += rowTotal;
            }

            Console.WriteLine(new string('-', lineWidth));
            Console.Write("{0,-14}", "Усього");

            double sumOfColTotals = 0;
            for (int c = 0; c < cols; c++)
            {
                sumOfColTotals += colTotals[c];
                if (sumMode)
                {
                    Console.Write($"{colTotals[c],8:F2}");
                }
                else
                {
                    Console.Write($"{colTotals[c],6:F0}");
                }
            }

            if (sumMode)
            {
                Console.WriteLine($"{sumOfRowTotals,10:F2}");
            }
            else
            {
                Console.WriteLine($"{sumOfRowTotals,8:F0}");
            }

            Console.WriteLine();
            Console.WriteLine("* — позиція вимкнена в довіднику, але її історичні дані збережено.");

            bool matches = Math.Abs(sumOfRowTotals - sumOfColTotals) < 1e-6;
            if (sumMode)
            {
                Console.WriteLine(
                    $"Перевірка підсумків: сума по рядках = {sumOfRowTotals:F2} грн, сума по стовпцях = {sumOfColTotals:F2} грн ({(matches ? "збігаються" : "помилка")}).");
            }
            else
            {
                Console.WriteLine(
                    $"Перевірка підсумків: сума по рядках = {sumOfRowTotals:F0}, сума по стовпцях = {sumOfColTotals:F0} ({(matches ? "збігаються" : "помилка")}).");
            }
        }

        static void ManageSpeciesCatalog(
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            ref int catCount,
            ref int nextCatId,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Доступ заборонено: керування довідником видів доступне лише адміністратору.");
                return;
            }

            Console.WriteLine("=== Довідник видів тварин ===");
            Console.WriteLine("1 — показати всі позиції довідника");
            Console.WriteLine("2 — додати новий вид тварини");
            Console.WriteLine("3 — вимкнути вид тварини");
            int action = ReadInt("Оберіть дію", 1, 3);
            Console.WriteLine();

            if (action == 1)
            {
                PrintAllSpecies(catIds, catNames, catActive, catCount);
            }
            else if (action == 2)
            {
                AddSpecies(catIds, catNames, catActive, ref catCount, ref nextCatId, ref hasUnsavedChanges);
            }
            else
            {
                DisableSpecies(catIds, catNames, catActive, catCount, ref hasUnsavedChanges);
            }
        }

        static void PrintAllSpecies(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник видів порожній.");
                return;
            }

            Console.WriteLine($"{"Код",4}  {"Назва виду",-20}  {"Статус",10}");
            Console.WriteLine(new string('-', 38));

            for (int i = 0; i < catCount; i++)
            {
                string status = catActive[i] ? "активний" : "вимкнений";
                Console.WriteLine($"{catIds[i],4}  {Fit(catNames[i], 20)}  {status,10}");
            }

            Console.WriteLine(new string('-', 38));
            Console.WriteLine($"Усього позицій у довіднику: {catCount}.");
        }

        static void AddSpecies(
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            ref int catCount,
            ref int nextCatId,
            ref bool hasUnsavedChanges)
        {
            if (catCount == CatCapacity)
            {
                Console.WriteLine("Довідник заповнений (максимум 20 позицій).");
                return;
            }

            string name = ReadNameText("Назва нового виду тварини: ", 2, 30);

            for (int i = 0; i < catCount; i++)
            {
                if (string.Equals(catNames[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Помилка: вид «{catNames[i]}» уже є в довіднику (код №{catIds[i]}).");
                    return;
                }
            }

            catIds[catCount] = nextCatId;
            catNames[catCount] = name;
            catActive[catCount] = true;

            catCount++;
            nextCatId++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Додано вид «{name}» під кодом №{catIds[catCount - 1]}.");
        }

        static void DisableSpecies(
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            int catCount,
            ref bool hasUnsavedChanges)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник видів порожній.");
                return;
            }

            PrintAllSpecies(catIds, catNames, catActive, catCount);
            Console.WriteLine();

            int id = ReadInt("Введіть код виду для вимкнення", 1, int.MaxValue);
            int index = FindCategoryIndexById(catIds, catCount, id);

            if (index == -1)
            {
                Console.WriteLine($"Виду з кодом №{id} у довіднику немає.");
                return;
            }

            if (!catActive[index])
            {
                Console.WriteLine($"Вид «{catNames[index]}» (код №{id}) уже вимкнений.");
                return;
            }

            catActive[index] = false;
            hasUnsavedChanges = true;
            Console.WriteLine($"Вид «{catNames[index]}» (код №{id}) вимкнено. Нові записи з ним створити не можна, але існуючі збережуть назву.");
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
                {
                    return i;
                }
            }

            return -1;
        }

        static void PrintVisitsHeader()
        {
            Console.WriteLine($"{"№",4}  {"Кличка",-12}  {"Вид",-12}  {"Вік",4}  {"Власник",-15}  {"Дата",10}  {"Діагноз",-22}  {"Вартість, грн",14}");
            Console.WriteLine(new string('-', 107));
        }

        static void PrintVisitRow(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            int i,
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            string speciesName = GetCategoryName(catIds, catNames, catCount, speciesIds[i]);
            Console.WriteLine(
                $"{ids[i],4}  {Fit(petNames[i], 12)}  {Fit(speciesName, 12)}  {ages[i],4}  {Fit(ownerLastNames[i], 15)}  {visitDates[i],10:dd.MM.yyyy}  {Fit(diagnoses[i], 22)}  {costs[i],14:F2}");
        }

        static void PrintVisitsFooter()
        {
            Console.WriteLine(new string('-', 107));
        }

        static void PrintAllVisits(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            int count,
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine("=== Журнал прийомів ветеринарної клініки ===");
            PrintVisitsHeader();

            for (int i = 0; i < count; i++)
            {
                PrintVisitRow(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                              i, catIds, catNames, catCount);
            }

            PrintVisitsFooter();
            Console.WriteLine($"Записів: {count}.");

            if (catCount > 0)
            {
                Console.Write("Кількість прийомів за видами тварин: ");
                for (int s = 0; s < catCount; s++)
                {
                    int speciesCount = CountVisitsBySpecies(speciesIds, count, catIds[s]);
                    Console.Write($"{catNames[s]} — {speciesCount}");
                    if (s < catCount - 1)
                    {
                        Console.Write(", ");
                    }
                }
                Console.WriteLine(".");
            }
        }

        static int CountVisitsBySpecies(int[] speciesIds, int count, int targetSpeciesId)
        {
            if (count <= 0)
            {
                return 0;
            }

            int total = 0;
            for (int i = 0; i < count; i++)
            {
                if (speciesIds[i] == targetSpeciesId)
                {
                    total++;
                }
            }

            return total;
        }

        static bool MatchesText(string text, string query, bool startsWithOnly)
        {
            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(query))
            {
                return false;
            }

            if (startsWithOnly)
            {
                return text.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            }

            return text.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static void SearchVisits(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            int count,
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine("=== Пошук записів ===");
            Console.WriteLine("1 — за кличкою тварини");
            Console.WriteLine("2 — за прізвищем власника");
            Console.WriteLine("3 — за діагнозом");
            Console.WriteLine("4 — за всіма текстовими полями одночасно");
            Console.WriteLine("5 — за діапазоном вартості прийому");
            int criterion = ReadInt("Оберіть критерій пошуку", 1, 5);
            Console.WriteLine();

            if (criterion == 5)
            {
                SearchByCostRange(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                  count, catIds, catNames, catCount);
                return;
            }

            Console.WriteLine("Режим пошуку:");
            Console.WriteLine("1 — шукати будь-де в рядку");
            Console.WriteLine("2 — шукати тільки з початку значення");
            int matchMode = ReadInt("Оберіть режим", 1, 2);
            bool startsWithOnly = (matchMode == 2);
            Console.WriteLine();

            string query = ReadNonEmptyText("Введіть пошуковий запит: ");

            if (criterion == 1)
            {
                SearchByTextField(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                  count, petNames, query, startsWithOnly, catIds, catNames, catCount);
            }
            else if (criterion == 2)
            {
                SearchByTextField(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                  count, ownerLastNames, query, startsWithOnly, catIds, catNames, catCount);
            }
            else if (criterion == 3)
            {
                SearchByTextField(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                  count, diagnoses, query, startsWithOnly, catIds, catNames, catCount);
            }
            else
            {
                SearchAcrossAllTextFields(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                          count, query, startsWithOnly, catIds, catNames, catCount);
            }
        }

        static void SearchByTextField(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            int count,
            string[] targetField,
            string query,
            bool startsWithOnly,
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            int foundCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (MatchesText(targetField[i], query, startsWithOnly))
                {
                    if (foundCount == 0)
                    {
                        Console.WriteLine();
                        PrintVisitsHeader();
                    }

                    PrintVisitRow(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                  i, catIds, catNames, catCount);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"\nЗа запитом «{query}» нічого не знайдено.");
            }
            else
            {
                PrintVisitsFooter();
                Console.WriteLine($"Знайдено записів: {foundCount}.");
            }
        }

        static void SearchAcrossAllTextFields(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            int count,
            string query,
            bool startsWithOnly,
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            int foundCount = 0;

            for (int i = 0; i < count; i++)
            {
                string speciesName = GetCategoryName(catIds, catNames, catCount, speciesIds[i]);
                string matchedFields = "";

                if (MatchesText(petNames[i], query, startsWithOnly))
                {
                    matchedFields = "кличка";
                }

                if (MatchesText(speciesName, query, startsWithOnly))
                {
                    matchedFields += matchedFields.Length > 0 ? ", вид" : "вид";
                }

                if (MatchesText(ownerLastNames[i], query, startsWithOnly))
                {
                    matchedFields += matchedFields.Length > 0 ? ", власник" : "власник";
                }

                if (MatchesText(diagnoses[i], query, startsWithOnly))
                {
                    matchedFields += matchedFields.Length > 0 ? ", діагноз" : "діагноз";
                }

                if (matchedFields.Length > 0)
                {
                    if (foundCount == 0)
                    {
                        Console.WriteLine();
                        Console.WriteLine($"{"№",4}  {"Кличка",-12}  {"Вид",-12}  {"Власник",-15}  {"Діагноз",-22}  {"Вартість, грн",13}  {"Збіг у полі",-20}");
                        Console.WriteLine(new string('-', 110));
                    }

                    Console.WriteLine(
                        $"{ids[i],4}  {Fit(petNames[i], 12)}  {Fit(speciesName, 12)}  {Fit(ownerLastNames[i], 15)}  {Fit(diagnoses[i], 22)}  {costs[i],13:F2}  {Fit(matchedFields, 20)}");
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"\nЗа запитом «{query}» збігів у жодному текстовому полі не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 110));
                Console.WriteLine($"Знайдено записів: {foundCount}.");
            }
        }

        static void SearchByCostRange(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            int count,
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            double minCost = ReadDouble("Мінімальна вартість, грн", 0, 100000);
            double maxCost = ReadDouble("Максимальна вартість, грн", 0, 100000);

            if (minCost > maxCost)
            {
                Console.WriteLine("Помилка: нижня межа не може бути більшою за верхню.");
                return;
            }

            int foundCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (costs[i] >= minCost && costs[i] <= maxCost)
                {
                    if (foundCount == 0)
                    {
                        Console.WriteLine();
                        PrintVisitsHeader();
                    }

                    PrintVisitRow(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                  i, catIds, catNames, catCount);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine($"\nЗаписів із вартістю від {minCost:F2} до {maxCost:F2} грн не знайдено.");
            }
            else
            {
                PrintVisitsFooter();
                Console.WriteLine($"Знайдено записів: {foundCount}.");
            }
        }

        static void EditVisit(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            int count,
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            int catCount,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Доступ заборонено: зміна записів доступна лише адміністратору.");
                return;
            }

            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            int id = ReadInt("Введіть номер картки для зміни", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Запису з номером №{id} немає.");
                return;
            }

            Console.WriteLine($"\n=== Редагування запису №{ids[index]} ===");
            Console.WriteLine("Натисніть Enter, щоб залишити поточне значення (у квадратних дужках) без змін.\n");

            petNames[index] = ReadOptionalNameText("Кличка тварини", petNames[index], 2, 30);

            if (HasActiveCategory(catActive, catCount))
            {
                PrintActiveSpeciesOptions(catIds, catNames, catActive, catCount);
                speciesIds[index] = ReadOptionalActiveCategoryId(
                    "Код виду тварини", catIds, catNames, catActive, catCount, speciesIds[index]);
            }
            else
            {
                Console.WriteLine("У довіднику немає активних видів — поле виду залишено без змін.");
            }

            ages[index] = ReadOptionalInt("Вік тварини (повних років)", 0, 40, ages[index]);
            ownerLastNames[index] = ReadOptionalNameText("Прізвище власника", ownerLastNames[index], 2, 40);
            visitDates[index] = ReadOptionalDate("Дата прийому (дд.мм.рррр)", visitDates[index]);
            diagnoses[index] = ReadOptionalDiagnosisText("Діагноз", diagnoses[index], 3, 80);
            costs[index] = ReadOptionalDouble("Вартість прийому, грн", 0, 100000, costs[index]);

            hasUnsavedChanges = true;
            Console.WriteLine($"\nЗапис №{ids[index]} успішно оновлено.");
        }

        static void DeleteVisit(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            ref int count,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Доступ заборонено: видалення записів доступне лише адміністратору.");
                return;
            }

            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            int id = ReadInt("Введіть номер картки для видалення", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} немає.");
                return;
            }

            Console.Write($"Справді видалити запис №{id} ({petNames[index]}, власник: {ownerLastNames[index]})? (так/ні): ");
            string confirm = Normalize(Console.ReadLine()).ToLower();

            if (confirm != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                petNames[i] = petNames[i + 1];
                speciesIds[i] = speciesIds[i + 1];
                ages[i] = ages[i + 1];
                ownerLastNames[i] = ownerLastNames[i + 1];
                visitDates[i] = visitDates[i + 1];
                diagnoses[i] = diagnoses[i + 1];
                costs[i] = costs[i + 1];
            }

            count--;
            hasUnsavedChanges = true;
            Console.WriteLine($"Запис №{id} видалено. Лишилося записів: {count}.");
        }

        static bool CalculateSummary(
            int[] ids,
            int[] speciesIds,
            double[] costs,
            int count,
            int[] catIds,
            int catCount,
            out int[] countsBySpecies,
            out double minCost,
            out int minCostId,
            out double maxCost,
            out int maxCostId,
            out double averageCost)
        {
            countsBySpecies = new int[catCount];

            if (count <= 0)
            {
                minCost = 0;
                minCostId = 0;
                maxCost = 0;
                maxCostId = 0;
                averageCost = 0;
                return false;
            }

            minCost = costs[0];
            minCostId = ids[0];
            maxCost = costs[0];
            maxCostId = ids[0];
            double sumCost = 0;

            for (int i = 0; i < count; i++)
            {
                int catIndex = FindCategoryIndexById(catIds, catCount, speciesIds[i]);
                if (catIndex >= 0)
                {
                    countsBySpecies[catIndex]++;
                }

                if (costs[i] < minCost)
                {
                    minCost = costs[i];
                    minCostId = ids[i];
                }

                if (costs[i] > maxCost)
                {
                    maxCost = costs[i];
                    maxCostId = ids[i];
                }

                sumCost += costs[i];
            }

            averageCost = sumCost / count;
            return true;
        }

        static void ShowSummary(
            int[] ids,
            int[] speciesIds,
            double[] costs,
            int count,
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            if (!CalculateSummary(ids, speciesIds, costs, count, catIds, catCount,
                                  out int[] countsBySpecies, out double minCost, out int minCostId,
                                  out double maxCost, out int maxCostId, out double averageCost))
            {
                Console.WriteLine("Сховище порожнє, підсумків немає.");
                return;
            }

            Console.WriteLine("=== Підсумки за записами прийомів ===");
            Console.WriteLine($"Кількість записів:        {count}");
            Console.WriteLine($"Найдорожчий прийом:       {maxCost:F2} грн (запис №{maxCostId})");
            Console.WriteLine($"Найдешевший прийом:       {minCost:F2} грн (запис №{minCostId})");
            Console.WriteLine($"Середня вартість прийому: {averageCost:F2} грн");

            if (catCount > 0)
            {
                Console.WriteLine();
                Console.WriteLine("Кількість прийомів за видами тварин (підсумкова величина теми):");
                for (int s = 0; s < catCount; s++)
                {
                    Console.WriteLine($"  {Fit(catNames[s], 14)}: {countsBySpecies[s]}");
                }
            }
        }

        static void AddVisit(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            ref int count,
            ref int nextId,
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            int catCount,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Доступ заборонено: додавання записів доступне лише адміністратору.");
                return;
            }

            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене (досягнуто максимум 100 записів).");
                return;
            }

            if (!HasActiveCategory(catActive, catCount))
            {
                Console.WriteLine("Немає активних видів у довіднику. Спочатку додайте вид у пункті 10.");
                return;
            }

            Console.WriteLine("=== Новий запис на прийом ===");
            string petName = ReadNameText("Кличка тварини: ", 2, 30);

            PrintActiveSpeciesOptions(catIds, catNames, catActive, catCount);
            int speciesId = ReadActiveCategoryId("Оберіть код виду тварини: ", catIds, catNames, catActive, catCount);

            int age = ReadInt("Вік тварини (повних років)", 0, 40);
            string ownerLastName = ReadNameText("Прізвище власника: ", 2, 40);
            DateTime visitDate = ReadDate("Дата прийому (дд.мм.рррр): ");
            string diagnosis = ReadDiagnosisText("Діагноз: ", 3, 80);
            double cost = ReadDouble("Вартість прийому, грн", 0, 100000);

            ids[count] = nextId;
            petNames[count] = petName;
            speciesIds[count] = speciesId;
            ages[count] = age;
            ownerLastNames[count] = ownerLastName;
            visitDates[count] = visitDate;
            diagnoses[count] = diagnosis;
            costs[count] = cost;

            count++;
            nextId++;
            hasUnsavedChanges = true;

            string speciesName = GetCategoryName(catIds, catNames, catCount, speciesId);
            Console.WriteLine($"\nДодано запис №{ids[count - 1]} ({speciesName}, кличка: {petName}, власник: {ownerLastName}).");
        }

        static void SeedVisits(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            ref int count,
            ref int nextId,
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            ref int catCount,
            ref int nextCatId,
            string currentRole,
            ref bool hasUnsavedChanges)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Доступ заборонено: заповнення тестовими даними доступне лише адміністратору.");
                return;
            }

            if (catCount == 0)
            {
                string[] defaultSpecies = { "Собаки", "Коти", "Птахи", "Гризуни", "Рептилії" };
                for (int i = 0; i < defaultSpecies.Length; i++)
                {
                    catIds[catCount] = nextCatId;
                    catNames[catCount] = defaultSpecies[i];
                    catActive[catCount] = true;
                    catCount++;
                    nextCatId++;
                }
                hasUnsavedChanges = true;
                Console.WriteLine("Довідник видів заповнено 5 базовими позиціями.");
            }

            if (!HasActiveCategory(catActive, catCount))
            {
                Console.WriteLine("У довіднику немає активних видів для створення тестових записів.");
                return;
            }

            string[] samplePets = { "Рекс", "Мурка", "Кеша", "Барон", "Хома", "Шелдон" };
            int[] sampleAges = { 4, 2, 1, 6, 1, 8 };
            string[] sampleOwners = { "Коваленко", "Бондаренко", "Ткаченко", "Мельник", "Шевченко", "Кравчук" };
            DateTime[] sampleDates =
            {
                new DateTime(2026, 3, 10),
                new DateTime(2026, 3, 18),
                new DateTime(2026, 4, 12),
                new DateTime(2026, 5, 14),
                new DateTime(2026, 5, 22),
                new DateTime(2026, 6, 18)
            };
            string[] sampleDiagnoses =
            {
                "Планова вакцинація",
                "Огляд; вітаміни",
                "Корекція дзьоба",
                "Лікування лапи",
                "Застуда",
                "Профілактика панцира"
            };
            double[] sampleCosts = { 650.0, 420.0, 350.0, 1150.0, 380.0, 500.0 };

            int added = 0;
            for (int i = 0; i < samplePets.Length; i++)
            {
                if (count == Capacity)
                {
                    Console.WriteLine("Сховище заповнене, решту тестових записів не додано.");
                    break;
                }

                int chosenCatId = catIds[0];
                int activeSeen = 0;
                int targetSlot = i;
                for (int attempt = 0; attempt < catCount * (i + 1); attempt++)
                {
                    int idx = attempt % catCount;
                    if (catActive[idx])
                    {
                        if (activeSeen == targetSlot)
                        {
                            chosenCatId = catIds[idx];
                            break;
                        }
                        activeSeen++;
                    }
                }

                ids[count] = nextId;
                petNames[count] = samplePets[i];
                speciesIds[count] = chosenCatId;
                ages[count] = sampleAges[i];
                ownerLastNames[count] = sampleOwners[i];
                visitDates[count] = sampleDates[i];
                diagnoses[count] = sampleDiagnoses[i];
                costs[count] = sampleCosts[i];

                count++;
                nextId++;
                added++;
            }

            if (added > 0)
            {
                hasUnsavedChanges = true;
            }

            Console.WriteLine($"Додано тестових записів: {added}. Усього в сховищі: {count}.");
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: №6 «Ветеринарна клініка».");
            Console.WriteLine("Головна сутність: «Прийом» (полів: 8).");
            Console.WriteLine("Довідник: «Вид» тварини. Користувачі: «Користувач» (полів: 6).");
            Console.WriteLine("Підсумкова величина: кількість прийомів за видами тварин.");
            Console.WriteLine();
            Console.WriteLine("Поля сутності «Прийом»:");
            Console.WriteLine("{0,-4}{1,-28}{2}", "№", "Поле", "Тип");
            Console.WriteLine("{0,-4}{1,-28}{2}", "1", "номер картки", "int");
            Console.WriteLine("{0,-4}{1,-28}{2}", "2", "кличка тварини", "string");
            Console.WriteLine("{0,-4}{1,-28}{2}", "3", "код виду (з довідника)", "int");
            Console.WriteLine("{0,-4}{1,-28}{2}", "4", "вік", "int");
            Console.WriteLine("{0,-4}{1,-28}{2}", "5", "прізвище власника", "string");
            Console.WriteLine("{0,-4}{1,-28}{2}", "6", "дата прийому", "DateTime");
            Console.WriteLine("{0,-4}{1,-28}{2}", "7", "діагноз", "string");
            Console.WriteLine("{0,-4}{1,-28}{2}", "8", "вартість", "double");
            Console.WriteLine();
            Console.WriteLine("Файли даних: records.txt, categories.txt, users.txt, records.csv.");
        }

        static void ShowCostTable(string currentRole)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Доступ заборонено: цей розрахунок доступний лише адміністратору.");
                return;
            }

            double start = ReadDouble("Початок проміжку ваги, кг", 0.1, 50);
            double end = ReadDouble("Кінець проміжку ваги, кг", start, 50);
            double step = ReadDouble("Крок, кг", 0.25, 10);

            Console.WriteLine();
            PrintCostTable(start, end, step);
        }

        static void PrintCostTable(double start, double end, double step)
        {
            if (step <= 0)
            {
                Console.WriteLine("Помилка: крок має бути більшим за нуль.");
                return;
            }

            Console.WriteLine("Вартість прийому залежно від ваги тварини");
            Console.WriteLine();
            Console.WriteLine("{0,10}{1,14}{2,16}", "Вага, кг", "Ліки, грн", "Прийом, грн");
            Console.WriteLine(new string('-', 40));

            for (double x = start; x <= end + 1e-9; x += step)
            {
                double medicine = CalculateMedicineCost(x, MedicinePerKg);
                double total = CalculateVisitCost(ConsultationFee, medicine);
                Console.WriteLine($"{x,10:F2}{medicine,14:F2}{total,16:F2}");
            }
        }

        static double CalculateMedicineCost(double weightKg, double pricePerKg)
        {
            return weightKg * pricePerKg;
        }

        static double CalculateVisitCost(double consultationFee, double medicineCost)
        {
            return consultationFee + medicineCost;
        }

        static void ShowVisitsTable(string[] catNames, int catCount, string[] days, string currentRole)
        {
            if (!IsAdmin(currentRole))
            {
                Console.WriteLine("Доступ заборонено: ця таблиця доступна лише адміністратору.");
                return;
            }

            if (catCount == 0)
            {
                Console.WriteLine("Довідник видів порожній.");
                return;
            }

            int rows = ReadInt("Скільки видів показати", 1, catCount);
            int cols = ReadInt("Скільки днів показати", 1, days.Length);

            Console.WriteLine();
            PrintVisitsTable(catNames, days, rows, cols);
        }

        static int CountVisits(int speciesIndex, int dayIndex)
        {
            return (speciesIndex * 3 + dayIndex * 5) % 7 + 1;
        }

        static void PrintVisitsTable(string[] species, string[] days, int rows, int cols)
        {
            Console.WriteLine("Кількість прийомів за видами тварин і днями тижня");
            Console.WriteLine();

            int[] columnTotals = new int[cols];
            int grandTotal = 0;

            Console.Write("{0,-12}", "Вид");
            for (int c = 0; c < cols; c++)
            {
                Console.Write("{0,6}", days[c]);
            }
            Console.WriteLine("{0,8}", "Усього");
            Console.WriteLine(new string('-', 12 + 6 * cols + 8));

            for (int r = 0; r < rows; r++)
            {
                int rowTotal = 0;
                Console.Write($"{Fit(species[r], 11)} ");

                for (int c = 0; c < cols; c++)
                {
                    int visits = CountVisits(r, c);
                    Console.Write("{0,6}", visits);
                    rowTotal += visits;
                    columnTotals[c] += visits;
                }

                Console.WriteLine("{0,8}", rowTotal);
                grandTotal += rowTotal;
            }

            Console.WriteLine(new string('-', 12 + 6 * cols + 8));
            Console.Write("{0,-12}", "Усього");
            for (int c = 0; c < cols; c++)
            {
                Console.Write("{0,6}", columnTotals[c]);
            }
            Console.WriteLine("{0,8}", grandTotal);
        }

        static string ReadNonEmptyText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(Console.ReadLine());

                if (text.Length == 0)
                {
                    Console.WriteLine("Помилка: поле не може бути порожнім.");
                    continue;
                }

                return text;
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(Console.ReadLine());

                if (!DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                                            DateTimeStyles.None, out DateTime date))
                {
                    Console.WriteLine("Помилка: введіть коректну дату у форматі дд.мм.рррр (наприклад, 25.11.2026).");
                    continue;
                }

                if (date.Year < 2000 || date.Year > 2100)
                {
                    Console.WriteLine("Помилка: рік має бути в межах від 2000 до 2100.");
                    continue;
                }

                return date;
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write($"{prompt} (від {min} до {max}): ");
                string text = Normalize(Console.ReadLine());

                if (!int.TryParse(text, out int value))
                {
                    Console.WriteLine("Помилка: потрібно ввести ціле число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write($"{prompt} (від {min} до {max}): ");
                string text = Normalize(Console.ReadLine());

                if (!double.TryParse(text.Replace(',', '.'), NumberStyles.Float,
                                     CultureInfo.InvariantCulture, out double value)
                    || double.IsNaN(value))
                {
                    Console.WriteLine("Помилка: потрібно ввести число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static string ReadOptionalNameText(string prompt, string currentValue, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue}]: ");
                string text = Normalize(Console.ReadLine());

                if (text.Length == 0)
                {
                    return currentValue;
                }

                if (text.Length < minLength)
                {
                    Console.WriteLine($"Помилка: потрібно щонайменше {minLength} символи або натиснути Enter.");
                    continue;
                }

                if (text.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: не більше {maxLength} символів.");
                    continue;
                }

                if (!LooksLikeName(text))
                {
                    Console.WriteLine("Помилка: допускаються лише літери, пробіли, дефіс і апостроф (щонайменше 2 літери).");
                    continue;
                }

                return text;
            }
        }

        static string ReadOptionalDiagnosisText(string prompt, string currentValue, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue}]: ");
                string text = Normalize(Console.ReadLine());

                if (text.Length == 0)
                {
                    return currentValue;
                }

                if (text.Length < minLength)
                {
                    Console.WriteLine($"Помилка: потрібно щонайменше {minLength} символи або натиснути Enter.");
                    continue;
                }

                if (text.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: не більше {maxLength} символів.");
                    continue;
                }

                if (!LooksLikeDiagnosis(text))
                {
                    Console.WriteLine("Помилка: діагноз має містити щонайменше 2 літери та не може складатися лише з цифр або спецсимволів.");
                    continue;
                }

                return text;
            }
        }

        static int ReadOptionalInt(string prompt, int min, int max, int currentValue)
        {
            while (true)
            {
                Console.Write($"{prompt} (від {min} до {max}) [{currentValue}]: ");
                string text = Normalize(Console.ReadLine());

                if (text.Length == 0)
                {
                    return currentValue;
                }
                if (!int.TryParse(text, out int value))
                {
                    Console.WriteLine("Помилка: потрібно ввести ціле число або натиснути Enter.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static DateTime ReadOptionalDate(string prompt, DateTime currentValue)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue:dd.MM.yyyy}]: ");
                string text = Normalize(Console.ReadLine());

                if (text.Length == 0)
                {
                    return currentValue;
                }
                if (!DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                                            DateTimeStyles.None, out DateTime date))
                {
                    Console.WriteLine("Помилка: введіть дату у форматі дд.мм.рррр або натисніть Enter.");
                    continue;
                }
                if (date.Year < 2000 || date.Year > 2100)
                {
                    Console.WriteLine("Помилка: рік має бути в межах від 2000 до 2100.");
                    continue;
                }
                return date;
            }
        }

        static double ReadOptionalDouble(string prompt, double min, double max, double currentValue)
        {
            while (true)
            {
                Console.Write($"{prompt} (від {min} до {max}) [{currentValue:F2}]: ");
                string text = Normalize(Console.ReadLine());

                if (text.Length == 0)
                {
                    return currentValue;
                }
                if (!double.TryParse(text.Replace(',', '.'), NumberStyles.Float,
                                     CultureInfo.InvariantCulture, out double value)
                    || double.IsNaN(value))
                {
                    Console.WriteLine("Помилка: потрібно ввести число або натиснути Enter.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }
    }
}