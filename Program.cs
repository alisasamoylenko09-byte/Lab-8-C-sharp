using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

// Лабораторна робота №8: Класи-колекції в C#
// Варіант 5: Служба кур'єрської доставки (використання List<T> та роботи з файлами)
namespace Lab8_Variant5_Delivery
{
    // ==========================================
    // ВЛАСНЕ ВИКЛЮЧЕННЯ (для перевірки введених даних)
    // ==========================================
    public class InvalidDeliveryDataException : Exception
    {
        public InvalidDeliveryDataException(string message) : base(message) { }
    }

    // ==========================================
    // КЛАС "ДОСТАВКА" (Містить 5 полів різного типу)
    // ==========================================
    public class DeliveryRecord
    {
        private string trackingNumber; // Номер посилки (рядок)
        private string recipientName;  // Прізвище одержувача (рядок)
        private double weightKg;       // Вага у кілограмах (дійсне число)
        private decimal priceUah;      // Вартість доставки в грн (десяткове число)
        private bool isExpress;        // Експрес-доставка (логічне значення)

        // Властивості з інкапсуляцією та перевірками (виключеннями)
        public string TrackingNumber
        {
            get => trackingNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new InvalidDeliveryDataException("Номер посилки не може бути порожнім.");
                trackingNumber = value.Trim();
            }
        }

        public string RecipientName
        {
            get => recipientName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new InvalidDeliveryDataException("Прізвище одержувача не може бути порожнім.");
                recipientName = value.Trim();
            }
        }

        public double WeightKg
        {
            get => weightKg;
            set
            {
                if (value <= 0)
                    throw new InvalidDeliveryDataException("Вага посилки має бути більшою за 0.");
                weightKg = value;
            }
        }

        public decimal PriceUah
        {
            get => priceUah;
            set
            {
                if (value < 0)
                    throw new InvalidDeliveryDataException("Вартість доставки не може бути від'ємною.");
                priceUah = value;
            }
        }

        public bool IsExpress
        {
            get => isExpress;
            set => isExpress = value;
        }

        // Конструктор за замовчуванням
        public DeliveryRecord()
        {
            TrackingNumber = "TN-0000";
            RecipientName = "Невідомо";
            WeightKg = 1.0;
            PriceUah = 100.0m;
            IsExpress = false;
        }

        // Конструктор з параметрами
        public DeliveryRecord(string trackingNumber, string recipientName, double weightKg, decimal priceUah, bool isExpress)
        {
            TrackingNumber = trackingNumber;
            RecipientName = recipientName;
            WeightKg = weightKg;
            PriceUah = priceUah;
            IsExpress = isExpress;
        }

        // Форматування для збереження у текстовий файл (через крапку з комою)
        public string ToFileString()
        {
            return $"{TrackingNumber};{RecipientName};{WeightKg};{PriceUah};{IsExpress}";
        }

        // Парсинг рядка з файлу у об'єкт DeliveryRecord
        public static DeliveryRecord FromFileString(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;
            string[] parts = line.Split(';');
            if (parts.Length < 5) return null;

            return new DeliveryRecord(
                parts[0],
                parts[1],
                double.Parse(parts[2]),
                decimal.Parse(parts[3]),
                bool.Parse(parts[4])
            );
        }

        // Виведення інформації у вигляді рядка таблиці
        public void Passport()
        {
            string expressStr = IsExpress ? "Так" : "Ні";
            Console.WriteLine($"| {TrackingNumber,-12} | {RecipientName,-16} | {WeightKg,-8:F1} | {PriceUah,-10:F2} | {expressStr,-8} |");
        }
    }

    // ==========================================
    // МЕНЕДЖЕР КОЛЕКЦІЇ (Робота з List<T> та файлом)
    // ==========================================
    public class DeliveryManager
    {
        private readonly string filePath = "delivery_db.txt";

        // Створення початкового файлу з 6 записами, якщо він відсутній
        public void EnsureFileExists()
        {
            if (!File.Exists(filePath))
            {
                using (StreamWriter sw = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    sw.WriteLine("TN-1001;Шевченко Т.;2,5;150,00;False");
                    sw.WriteLine("TN-1002;Коваленко О.;0,8;90,50;True");
                    sw.WriteLine("TN-1003;Петренко А.;5,0;300,00;False");
                    sw.WriteLine("TN-1004;Мельник І.;1,2;110,00;True");
                    sw.WriteLine("TN-1005;Бондар С.;3,4;220,00;False");
                    sw.WriteLine("TN-1006;Гриценко Н.;0,5;75,00;True");
                }
            }
        }

        // Завантаження даних із файлу у List<T>
        public List<DeliveryRecord> Load()
        {
            EnsureFileExists();
            List<DeliveryRecord> list = new List<DeliveryRecord>();
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

            foreach (string line in lines)
            {
                DeliveryRecord rec = DeliveryRecord.FromFileString(line);
                if (rec != null) list.Add(rec);
            }
            return list;
        }

        // Збереження колекції List<T> назад у файл
        public void Save(List<DeliveryRecord> list)
        {
            using (StreamWriter sw = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                foreach (var r in list)
                {
                    sw.WriteLine(r.ToFileString());
                }
            }
        }

        // Виведення таблиці на екран
        public void PrintTable(List<DeliveryRecord> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Колекція порожня.");
                return;
            }

            Console.WriteLine(new string('-', 63));
            Console.WriteLine($"| {"Трекінг",-12} | {"Одержувач",-16} | {"Вага(кг)",-8} | {"Ціна(грн)",-10} | {"Експрес",-8} |");
            Console.WriteLine(new string('-', 63));
            foreach (var r in list)
            {
                r.Passport();
            }
            Console.WriteLine(new string('-', 63));
        }

        // Інтерактивне введення нового запису з клавіатури
        public DeliveryRecord InputRecord()
        {
            try
            {
                Console.Write("Введіть номер посилки (напр. TN-2007): ");
                string tr = Console.ReadLine().Trim();

                Console.Write("Введіть прізвище одержувача: ");
                string name = Console.ReadLine().Trim();

                Console.Write("Введіть вагу (кг): ");
                double w = double.Parse(Console.ReadLine());

                Console.Write("Введіть вартість (грн): ");
                decimal p = decimal.Parse(Console.ReadLine());

                Console.Write("Чи експрес-доставка? (так/ні): ");
                string expInput = Console.ReadLine().Trim().ToLower();
                bool exp = (expInput == "так" || expInput == "1" || expInput == "true" || expInput == "yes");

                return new DeliveryRecord(tr, name, w, p, exp);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка введення даних: " + ex.Message);
                return null;
            }
        }
    }

    // ==========================================
    // ГОЛОВНИЙ КЛАС ПРОГРАМИ З МЕНЮ
    // ==========================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            DeliveryManager manager = new DeliveryManager();
            manager.EnsureFileExists();

            bool isRunning = true;

            // Головний цикл меню (управління за допомогою натискання літер)
            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("=========================================================================");
                Console.WriteLine("                          Old post office. Архів                         ");
                Console.WriteLine("=========================================================================");
                Console.WriteLine("[п] — Переглянути всі посилки з файлу");
                Console.WriteLine("[д] — Додати новий запис");
                Console.WriteLine("[р] — Редагувати запис");
                Console.WriteLine("[в] — Видалити запис");
                Console.WriteLine("[с] — Сортувати та вивести впорядковану інформацію");
                Console.WriteLine("[х] — Вихід з програми");
                Console.WriteLine("=========================================================================");
                Console.Write("Ваш вибір: ");

                ConsoleKeyInfo keyInfo = Console.ReadKey();
                Console.WriteLine();

                List<DeliveryRecord> deliveries = manager.Load();
                char symbol = char.ToLower(keyInfo.KeyChar);

                switch (symbol)
                {
                    case 'п': // Перегляд
                        Console.WriteLine("\n--- СПИСОК ПОСИЛОК ---");
                        manager.PrintTable(deliveries);
                        break;

                    case 'д': // Додавання
                        Console.WriteLine("\n--- ДОДАВАННЯ НОВОГО ЗАПИСУ ---");
                        DeliveryRecord newRec = manager.InputRecord();
                        if (newRec != null)
                        {
                            deliveries.Add(newRec); // Використання методу Add згідно з вимогою
                            manager.Save(deliveries);
                            Console.WriteLine("Запис успішно додано!");
                        }
                        break;

                    case 'р': // Редагування
                        Console.WriteLine("\n--- РЕДАГУВАННЯ ЗАПИСУ ---");
                        manager.PrintTable(deliveries);
                        Console.Write($"Введіть номер запису для редагування (1 - {deliveries.Count}): ");
                        if (int.TryParse(Console.ReadLine(), out int editIdx) && editIdx >= 1 && editIdx <= deliveries.Count)
                        {
                            Console.WriteLine("Введіть нові дані:");
                            DeliveryRecord updatedRec = manager.InputRecord();
                            if (updatedRec != null)
                            {
                                deliveries[editIdx - 1] = updatedRec;
                                manager.Save(deliveries);
                                Console.WriteLine("Запис успішно оновлено!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Невірний номер запису.");
                        }
                        break;

                    case 'в': // Видалення
                        Console.WriteLine("\n--- ВИДАЛЕННЯ ЗАПИСУ ---");
                        manager.PrintTable(deliveries);
                        Console.Write($"Введіть номер запису для видалення (1 - {deliveries.Count}): ");
                        if (int.TryParse(Console.ReadLine(), out int delIdx) && delIdx >= 1 && delIdx <= deliveries.Count)
                        {
                            deliveries.RemoveAt(delIdx - 1); // Використання методів видалення
                            manager.Save(deliveries);
                            Console.WriteLine("Запис успішно видалено!");
                        }
                        else
                        {
                            Console.WriteLine("Невірний номер запису.");
                        }
                        break;

                    case 'с': // Сортування
                        Console.WriteLine("\n--- СОРТУВАННЯ ІНФОРМАЦІЇ ---");
                        deliveries.Sort((x, y) => x.PriceUah.CompareTo(y.PriceUah));
                        Console.WriteLine("Список відсортовано за вартістю (зростання):");
                        manager.PrintTable(deliveries);
                        break;

                    case 'х': // Вихід за літерою "х"
                    case 'x': // Підтримка латинської х на випадок розкладки
                        isRunning = false;
                        Console.WriteLine("Програму завершено. До побачення!");
                        break;

                    default:
                        Console.WriteLine("Невідома клавіша! Виберіть пункт з меню.");
                        break;
                }

                if (isRunning)
                {
                    Console.WriteLine("\nНатисніть будь-яку клавішу, щоб продовжити...");
                    Console.ReadKey();
                }
            }
        }
    }
}