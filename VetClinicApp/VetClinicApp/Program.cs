using System;
using System.Globalization;
using System.Text;

namespace VetClinic
{
    internal class Program
    {
        // Сталі ціни та місткість сховища
        const double ConsultationFee = 300.0; // вартість консультації, грн
        const double MedicinePerKg = 12.5;    // вартість ліків за 1 кг ваги, грн
        const int Capacity = 100;             // максимальна кількість записів у сховищі

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            // Довідники з попередніх робіт
            string[] species = { "Собаки", "Коти", "Птахи", "Гризуни", "Рептилії" };
            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };

            // Паралельні масиви для 8 полів сутності «Прийом»
            int[] ids = new int[Capacity];                  // 1. номер картки (призначає програма)
            string[] petNames = new string[Capacity];       // 2. кличка тварини
            int[] speciesIds = new int[Capacity];           // 3. код виду (з довідника: 1..5)
            int[] ages = new int[Capacity];                 // 4. вік (повних років)
            string[] ownerLastNames = new string[Capacity]; // 5. прізвище власника
            DateTime[] visitDates = new DateTime[Capacity]; // 6. дата прийому
            string[] diagnoses = new string[Capacity];      // 7. діагноз
            double[] costs = new double[Capacity];          // 8. вартість, грн

            int count = 0;  // скільки записів реально збережено в масивах
            int nextId = 1; // лічильник номерів карток (не скидається при видаленні)

            while (running)
            {
                ShowMenu();
                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintAllVisits(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                       count, species);
                        Pause();
                        break;
                    case "2":
                        AddVisit(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                 ref count, ref nextId, species);
                        Pause();
                        break;
                    case "3":
                        SearchVisits(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                     count);
                        Pause();
                        break;
                    case "4":
                        EditVisit(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                  count, species);
                        Pause();
                        break;
                    case "5":
                        DeleteVisit(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                    ref count);
                        Pause();
                        break;
                    case "6":
                        ShowSummary(ids, speciesIds, costs, count, species);
                        Pause();
                        break;
                    case "7":
                        SeedVisits(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                   ref count, ref nextId);
                        Pause();
                        break;
                    case "8": ShowAbout(); Pause(); break;
                    case "9": ShowCostTable(); Pause(); break;
                    case "10": ShowVisitsTable(species, days); Pause(); break;
                    case "0": running = false; break;
                    default: ShowUnknownChoice(); Pause(); break;
                }
            }

            Console.WriteLine("До побачення.");
        }

        // Виводить головне меню застосунку
        static void ShowMenu()
        {
            Console.WriteLine("=== Ветеринарна клініка ===");
            Console.WriteLine("1 — показати всі записи");
            Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — знайти за умовою");
            Console.WriteLine("4 — змінити запис");
            Console.WriteLine("5 — видалити запис");
            Console.WriteLine("6 — підсумки за записами");
            Console.WriteLine("7 — заповнити тестовими записами (6 шт.)");
            Console.WriteLine("8 — довідка про застосунок");
            Console.WriteLine("9 — вартість прийому залежно від ваги тварини");
            Console.WriteLine("10 — прийоми за видами тварин і днями тижня");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Повідомлення про неправильний пункт меню
        static void ShowUnknownChoice()
        {
            Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
        }

        // Пауза після дії, щоб користувач встиг прочитати результат
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // Лінійний пошук індексу запису за номером картки. Повертає -1, якщо запис не знайдено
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

        // Друкує шапку таблиці прийомів
        static void PrintVisitsHeader()
        {
            Console.WriteLine("Коди видів: 1 — Собаки, 2 — Коти, 3 — Птахи, 4 — Гризуни, 5 — Рептилії");
            Console.WriteLine();
            Console.WriteLine($"{"№",4}  {"Кличка",-12}{"Вид",4}  {"Вік",4}  {"Власник",-15}{"Дата",12}  {"Діагноз",-22}{"Вартість, грн",14}");
            Console.WriteLine(new string('-', 93));
        }

        // Друкує один рядок таблиці прийомів за індексом i
        static void PrintVisitRow(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            int i)
        {
            Console.WriteLine(
                $"{ids[i],4}  {petNames[i],-12}{speciesIds[i],4}  {ages[i],4}  {ownerLastNames[i],-15}{visitDates[i],12:dd.MM.yyyy}  {diagnoses[i],-22}{costs[i],14:F2}");
        }

        // Друкує нижню лінію таблиці
        static void PrintVisitsFooter()
        {
            Console.WriteLine(new string('-', 93));
        }

        // Виводить усі збережені записи у вигляді вирівняної таблиці
        // та підсумкову величину теми під нею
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
            string[] species)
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
                PrintVisitRow(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs, i);
            }

            PrintVisitsFooter();
            Console.WriteLine($"Записів: {count}.");

            // Підсумкова величина теми (кількість прийомів за видами тварин)
            Console.Write("Кількість прийомів за видами тварин: ");
            for (int s = 0; s < species.Length; s++)
            {
                int speciesCount = CountVisitsBySpecies(speciesIds, count, s + 1);
                Console.Write($"{species[s]} — {speciesCount}");
                if (s < species.Length - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine(".");
        }

        // Підраховує кількість прийомів для заданого коду виду тварини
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

        // Пункт меню 3: вибір режиму пошуку (за текстом або за діапазоном вартості)
        static void SearchVisits(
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
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine("=== Пошук записів ===");
            Console.WriteLine("1 — за частиною клички тварини");
            Console.WriteLine("2 — за частиною прізвища власника");
            Console.WriteLine("3 — за діапазоном вартості прийому");
            int mode = ReadInt("Оберіть критерій пошуку", 1, 3);
            Console.WriteLine();

            if (mode == 1)
            {
                string query = ReadText("Введіть частину клички тварини: ");
                SearchByTextField(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                  count, petNames, query);
            }
            else if (mode == 2)
            {
                string query = ReadText("Введіть частину прізвища власника: ");
                SearchByTextField(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                  count, ownerLastNames, query);
            }
            else
            {
                SearchByCostRange(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs,
                                  count);
            }
        }

        // Пошук за входженням підрядка у вибране текстове поле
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
            string query)
        {
            int foundCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (targetField[i].Contains(query))
                {
                    if (foundCount == 0)
                    {
                        Console.WriteLine();
                        PrintVisitsHeader();
                    }

                    PrintVisitRow(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs, i);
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

        // Пошук за числовим діапазоном вартості прийому [minCost; maxCost]
        static void SearchByCostRange(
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

                    PrintVisitRow(ids, petNames, speciesIds, ages, ownerLastNames, visitDates, diagnoses, costs, i);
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

        // Пункт меню 4: зміна полів існуючого запису за номером картки.
        // Порожній Enter залишає значення поля без змін, номер картки не редагується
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
            string[] species)
        {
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
            Console.WriteLine("Натисніть Enter, щоб залишити поточне значення (у квадратних дужках) без змін.");
            Console.WriteLine("Довідник видів: 1 — Собаки, 2 — Коти, 3 — Птахи, 4 — Гризуни, 5 — Рептилії\n");

            petNames[index] = ReadOptionalText("Кличка тварини", petNames[index]);
            speciesIds[index] = ReadOptionalInt("Код виду тварини", 1, species.Length, speciesIds[index]);
            ages[index] = ReadOptionalInt("Вік тварини (повних років)", 0, 40, ages[index]);
            ownerLastNames[index] = ReadOptionalText("Прізвище власника", ownerLastNames[index]);
            visitDates[index] = ReadOptionalDate("Дата прийому (дд.мм.рррр)", visitDates[index]);
            diagnoses[index] = ReadOptionalText("Діагноз", diagnoses[index]);
            costs[index] = ReadOptionalDouble("Вартість прийому, грн", 0, 100000, costs[index]);

            Console.WriteLine($"\nЗапис №{ids[index]} успішно оновлено.");
        }

        // Пункт меню 5: видалення запису за номером зі зсувом усіх паралельних масивів вліво
        static void DeleteVisit(
            int[] ids,
            string[] petNames,
            int[] speciesIds,
            int[] ages,
            string[] ownerLastNames,
            DateTime[] visitDates,
            string[] diagnoses,
            double[] costs,
            ref int count)
        {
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
            string confirm = (Console.ReadLine() ?? "").Trim().ToLower();

            if (confirm != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            // Зсуваємо елементи всіх 8 паралельних масивів вліво в одному циклі до count - 1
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
            Console.WriteLine($"Запис №{id} видалено. Лишилося записів: {count}.");
        }

        // Рівень Б: рахує всі підсумкові показники за ОДИН прохід циклу і віддає їх через out-параметри.
        // Нічого не виводить у консоль; повертає false, якщо сховище порожнє
        static bool CalculateSummary(
            int[] ids,
            int[] speciesIds,
            double[] costs,
            int count,
            int speciesCount,
            out int[] countsBySpecies,
            out double minCost,
            out int minCostId,
            out double maxCost,
            out int maxCostId,
            out double averageCost)
        {
            countsBySpecies = new int[speciesCount];

            if (count <= 0)
            {
                minCost = 0;
                minCostId = 0;
                maxCost = 0;
                maxCostId = 0;
                averageCost = 0;
                return false;
            }

            // Початкові значення мінімуму й максимуму беремо з першого елемента (індекс 0)
            minCost = costs[0];
            minCostId = ids[0];
            maxCost = costs[0];
            maxCostId = ids[0];
            double sumCost = 0;

            // Усі підсумки обчислюються в одному проході масиву
            for (int i = 0; i < count; i++)
            {
                int speciesIndex = speciesIds[i] - 1;
                if (speciesIndex >= 0 && speciesIndex < speciesCount)
                {
                    countsBySpecies[speciesIndex]++;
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

        // Пункт меню 6 (Рівень Б): викликає CalculateSummary та виводить підсумки на екран
        static void ShowSummary(
            int[] ids,
            int[] speciesIds,
            double[] costs,
            int count,
            string[] species)
        {
            if (!CalculateSummary(ids, speciesIds, costs, count, species.Length,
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
            Console.WriteLine();
            Console.WriteLine("Кількість прийомів за видами тварин (підсумкова величина теми):");

            for (int s = 0; s < species.Length; s++)
            {
                Console.WriteLine($"  {species[s],-10}: {countsBySpecies[s]}");
            }
        }

        // Додає новий запис про прийом у паралельні масиви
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
            string[] species)
        {
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене (досягнуто максимум 100 записів).");
                return;
            }

            Console.WriteLine("=== Новий запис на прийом ===");
            string petName = ReadText("Кличка тварини: ");

            Console.WriteLine("Довідник видів: 1 — Собаки, 2 — Коти, 3 — Птахи, 4 — Гризуни, 5 — Рептилії");
            int speciesId = ReadInt("Код виду тварини", 1, species.Length);

            int age = ReadInt("Вік тварини (повних років)", 0, 40);
            string ownerLastName = ReadText("Прізвище власника: ");
            DateTime visitDate = ReadDate("Дата прийому (дд.мм.рррр): ");
            string diagnosis = ReadText("Діагноз: ");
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

            Console.WriteLine($"\nДодано запис №{ids[count - 1]} (тварина: {petName}, власник: {ownerLastName}).");
        }

        // Заповнює сховище 6 готовими записами без запитань з клавіатури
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
            ref int nextId)
        {
            string[] samplePets = { "Рекс", "Мурка", "Кеша", "Барон", "Хома", "Шелдон" };
            int[] sampleSpecies = { 1, 2, 3, 1, 4, 5 };
            int[] sampleAges = { 4, 2, 1, 6, 1, 8 };
            string[] sampleOwners = { "Коваленко", "Бондаренко", "Ткаченко", "Мельник", "Шевченко", "Кравчук" };
            DateTime[] sampleDates =
            {
                new DateTime(2026, 11, 10),
                new DateTime(2026, 11, 11),
                new DateTime(2026, 11, 12),
                new DateTime(2026, 11, 14),
                new DateTime(2026, 11, 15),
                new DateTime(2026, 11, 18)
            };
            string[] sampleDiagnoses =
            {
                "Планова вакцинація",
                "Огляд та вітаміни",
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

                ids[count] = nextId;
                petNames[count] = samplePets[i];
                speciesIds[count] = sampleSpecies[i];
                ages[count] = sampleAges[i];
                ownerLastNames[count] = sampleOwners[i];
                visitDates[count] = sampleDates[i];
                diagnoses[count] = sampleDiagnoses[i];
                costs[count] = sampleCosts[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}. Усього в сховищі: {count}.");
        }

        // Довідка про тему, сутність і поля
        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: №6 «Ветеринарна клініка».");
            Console.WriteLine("Головна сутність: «Прийом» (полів: 8).");
            Console.WriteLine("Довідник: «Вид» тварини.");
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
            Console.WriteLine("Поля довідника «Вид»: код (int), назва (string), чи активний (bool).");
        }

        // Питає межі й крок, потім викликає табулювання
        static void ShowCostTable()
        {
            double start = ReadDouble("Початок проміжку ваги, кг", 0.1, 50);
            double end = ReadDouble("Кінець проміжку ваги, кг", start, 50);
            double step = ReadDouble("Крок, кг", 0.25, 10);

            Console.WriteLine();
            PrintCostTable(start, end, step);
        }

        // Табулювання вартості прийому залежно від ваги тварини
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

        // Питає розміри таблиці за видами й днями та викликає виведення
        static void ShowVisitsTable(string[] species, string[] days)
        {
            int rows = ReadInt("Скільки видів показати", 1, species.Length);
            int cols = ReadInt("Скільки днів показати", 1, days.Length);

            Console.WriteLine();
            PrintVisitsTable(species, days, rows, cols);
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
                Console.Write("{0,-12}", species[r]);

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

        // Питає непорожній рядок тексту
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();

                if (text.Length == 0)
                {
                    Console.WriteLine("Помилка: поле не може бути порожнім.");
                    continue;
                }

                return text;
            }
        }

        // Питає дату у форматі дд.мм.рррр
        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();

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

        // Питає ціле число в межах [min; max]
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write($"{prompt} (від {min} до {max}): ");
                string text = (Console.ReadLine() ?? "").Trim();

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

        // Питає дробове число в межах [min; max] (підтримує і крапку, і кому)
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write($"{prompt} (від {min} до {max}): ");
                string text = (Console.ReadLine() ?? "").Trim();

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

        // Необов'язковий текст для редагування: порожній Enter повертає поточне значення
        static string ReadOptionalText(string prompt, string currentValue)
        {
            Console.Write($"{prompt} [{currentValue}]: ");
            string text = (Console.ReadLine() ?? "").Trim();
            return text.Length > 0 ? text : currentValue;
        }

        // Необов'язкове ціле число для редагування: порожній Enter повертає поточне значення
        static int ReadOptionalInt(string prompt, int min, int max, int currentValue)
        {
            while (true)
            {
                Console.Write($"{prompt} (від {min} до {max}) [{currentValue}]: ");
                string text = (Console.ReadLine() ?? "").Trim();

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

        // Необов'язкова дата для редагування: порожній Enter повертає поточне значення
        static DateTime ReadOptionalDate(string prompt, DateTime currentValue)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue:dd.MM.yyyy}]: ");
                string text = (Console.ReadLine() ?? "").Trim();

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

        // Необов'язкове дробове число для редагування: порожній Enter повертає поточне значення
        static double ReadOptionalDouble(string prompt, double min, double max, double currentValue)
        {
            while (true)
            {
                Console.Write($"{prompt} (від {min} до {max}) [{currentValue:F2}]: ");
                string text = (Console.ReadLine() ?? "").Trim();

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