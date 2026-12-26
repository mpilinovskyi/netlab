using System.Diagnostics;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace Lab4_Pilinovskyi;

record Parcel(string TrackingNumber, string Carrier, string City, string Status, double WeightKg, int DaysInTransit);

record Order(string OrderId, string Customer, string TrackingNumber);

record OrderStatusRow(string OrderId, string Customer, string TrackingNumber, string Status, string City);

class Program
{
    private const string StatusInTransit = "В дорозі";
    private const string StatusAtOffice = "У відділенні";
    private const string StatusReceived = "Отримано";
    private const string StatusUnknown = "статус невідомий";

    // Стан програми: завантажені посилки.
    static List<Parcel> _parcels = new();

    // Налаштування JSON: відступи та читабельна кирилиця.
    static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    // Замовлення магазину — заповнені в коді (ORD-007 та ORD-011 мають неіснуючі номери відправлень).
    static readonly List<Order> _orders = new()
    {
        new("ORD-001", "Іваненко Іван", "SP1001"),
        new("ORD-002", "Іваненко Іван", "ED2003"),
        new("ORD-003", "Іваненко Іван", "P243005"),
        new("ORD-004", "Петренко Олена", "SP1003"),
        new("ORD-005", "Петренко Олена", "ED2005"),
        new("ORD-006", "Коваль Марія", "P243002"),
        new("ORD-007", "Коваль Марія", "SP9999"),
        new("ORD-008", "Шевченко Андрій", "ED2001"),
        new("ORD-009", "Шевченко Андрій", "P243008"),
        new("ORD-010", "Мельник Ольга", "SP1007"),
        new("ORD-011", "Мельник Ольга", "XX0000"),
    };

    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n=== Відстеження посилок ===");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("1. Завантажити дані служб доставки (одночасно)");
            Console.WriteLine("2. Завантажити дані служб доставки (послідовно)");
            Console.WriteLine("3. Статистика за службами");
            Console.WriteLine("4. Середній термін доставки отриманих посилок");
            Console.WriteLine("5. Затримані посилки");
            Console.WriteLine("6. Замовлення клієнта");
            Console.WriteLine("7. Зберегти звіт про замовлення у файл");

            int choice = ReadInt("Ваш вибір: ", 0, 7);

            isRunning = choice switch
            {
                1 => await HandleLoadAsync(parallel: true),
                2 => await HandleLoadAsync(parallel: false),
                3 => HandleStatsByCarrier(),
                4 => HandleAverageDelivery(),
                5 => HandleDelayed(),
                6 => HandleCustomerOrders(),
                7 => await HandleSaveReportAsync(),
                0 => false,
                _ => true // недосяжно: ReadInt обмежує ввід діапазоном 0–7
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    // === Асинхронні «джерела даних» (імітація звернення до служб доставки) ===

    static async Task<List<Parcel>> LoadShvydkoPoshtaAsync()
    {
        await Task.Delay(2000);

        return new List<Parcel>
        {
            new("SP1001", "ШвидкоПошта", "Київ", StatusInTransit, 2.5, 3),
            new("SP1002", "ШвидкоПошта", "Львів", StatusAtOffice, 1.2, 2),
            new("SP1003", "ШвидкоПошта", "Одеса", StatusReceived, 0.8, 4),
            new("SP1004", "ШвидкоПошта", "Вінниця", StatusReceived, 3.1, 2),
            new("SP1005", "ШвидкоПошта", "Харків", StatusInTransit, 5.0, 7),
            new("SP1006", "ШвидкоПошта", "Київ", StatusReceived, 1.0, 1),
            new("SP1007", "ШвидкоПошта", "Дніпро", StatusInTransit, 0.5, 9),
            new("SP1008", "ШвидкоПошта", "Львів", StatusReceived, 2.2, 3),
        };
    }

    static async Task<List<Parcel>> LoadExpressAsync()
    {
        await Task.Delay(1500);

        return new List<Parcel>
        {
            new("ED2001", "ЕкспресДоставка", "Київ", StatusReceived, 4.0, 2),
            new("ED2002", "ЕкспресДоставка", "Вінниця", StatusInTransit, 1.5, 5),
            new("ED2003", "ЕкспресДоставка", "Одеса", StatusAtOffice, 2.0, 3),
            new("ED2004", "ЕкспресДоставка", "Харків", StatusReceived, 0.6, 5),
            new("ED2005", "ЕкспресДоставка", "Львів", StatusInTransit, 7.5, 8),
            new("ED2006", "ЕкспресДоставка", "Дніпро", StatusReceived, 1.1, 4),
            new("ED2007", "ЕкспресДоставка", "Київ", StatusAtOffice, 3.3, 1),
            new("ED2008", "ЕкспресДоставка", "Вінниця", StatusReceived, 0.9, 2),
        };
    }

    static async Task<List<Parcel>> LoadPosylka24Async()
    {
        await Task.Delay(1000);

        return new List<Parcel>
        {
            new("P243001", "Посилка24", "Київ", StatusInTransit, 2.8, 6),
            new("P243002", "Посилка24", "Одеса", StatusReceived, 1.4, 6),
            new("P243003", "Посилка24", "Харків", StatusAtOffice, 0.7, 3),
            new("P243004", "Посилка24", "Львів", StatusReceived, 6.0, 7),
            new("P243005", "Посилка24", "Дніпро", StatusInTransit, 3.9, 10),
            new("P243006", "Посилка24", "Вінниця", StatusReceived, 2.4, 5),
            new("P243007", "Посилка24", "Київ", StatusReceived, 1.8, 4),
            new("P243008", "Посилка24", "Одеса", StatusInTransit, 4.2, 2),
        };
    }

    // === Методи для кожного пункту меню ===

    static async Task<bool> HandleLoadAsync(bool parallel)
    {
        Console.WriteLine(parallel ? "Завантаження (одночасно)..." : "Завантаження (послідовно)...");
        var sw = Stopwatch.StartNew();
        List<Parcel>[] parts;

        if (parallel)
        {
            // Усі три запити запускаються одразу, чекаємо на найдовший.
            parts = await Task.WhenAll(LoadShvydkoPoshtaAsync(), LoadExpressAsync(), LoadPosylka24Async());
        }
        else
        {
            // Кожен наступний запит стартує лише після завершення попереднього.
            parts = new[] { await LoadShvydkoPoshtaAsync(), await LoadExpressAsync(), await LoadPosylka24Async() };
        }

        sw.Stop();

        _parcels = parts.SelectMany(p => p).ToList();

        Console.WriteLine($"Усього посилок: {_parcels.Count}, час: {sw.ElapsedMilliseconds} мс.");
        return true;
    }

    // Запит 1: GroupBy + агрегатні функції Count / Sum, проєкція в анонімний тип, OrderBy.
    static bool HandleStatsByCarrier()
    {
        if (!HasData())
        {
            return true;
        }

        var stats = _parcels
            .GroupBy(p => p.Carrier)
            .Select(g => new
            {
                Carrier = g.Key,
                InTransit = g.Count(p => p.Status == StatusInTransit),
                AtOffice = g.Count(p => p.Status == StatusAtOffice),
                Received = g.Count(p => p.Status == StatusReceived),
                TotalWeight = g.Sum(p => p.WeightKg)
            })
            .OrderBy(s => s.Carrier);

        foreach (var s in stats)
        {
            Console.WriteLine($"{s.Carrier,-16} в дорозі: {s.InTransit}, у відділенні: {s.AtOffice}, " +
                              $"отримано: {s.Received}, вага: {s.TotalWeight:F1} кг");
        }

        return true;
    }

    // Запит 2: Where (лише «Отримано») + GroupBy + Average + OrderBy.
    static bool HandleAverageDelivery()
    {
        if (!HasData())
        {
            return true;
        }

        var rows = _parcels
            .GroupBy(p => p.Carrier)
            .Select(g => new
            {
                Carrier = g.Key,
                // double? — для служби без отриманих посилок Average повертає null, а не кидає виняток.
                AvgDays = g.Where(p => p.Status == StatusReceived)
                           .Select(p => (double?)p.DaysInTransit)
                           .Average()
            })
            .OrderBy(r => r.AvgDays ?? double.MaxValue)
            .ThenBy(r => r.Carrier);

        foreach (var r in rows)
        {
            string text = r.AvgDays is null ? "немає отриманих посилок" : $"{r.AvgDays.Value:F1} дн.";
            Console.WriteLine($"{r.Carrier,-16} {text}");
        }

        return true;
    }

    // Запит 3: query-синтаксис — where, orderby descending, проєкція в анонімний тип.
    static bool HandleDelayed()
    {
        if (!HasData())
        {
            return true;
        }

        int days = ReadInt("Скільки днів у дорозі (N): ", 1, 365);

        var delayed =
            (from p in _parcels
             where p.Status == StatusInTransit && p.DaysInTransit > days
             orderby p.DaysInTransit descending, p.Carrier
             select new { p.TrackingNumber, p.Carrier, p.City, p.DaysInTransit })
            .ToList();

        if (!delayed.Any())
        {
            Console.WriteLine($"Посилок «{StatusInTransit}» довше {days} дн. немає.");
            return true;
        }

        foreach (var d in delayed)
        {
            Console.WriteLine($"{d.TrackingNumber,-9} {d.Carrier,-16} {d.City,-8} {d.DaysInTransit} дн.");
        }

        return true;
    }

    // Запит 4: GroupJoin замовлень із посилками, щоб не втратити замовлення без пари; Any.
    static bool HandleCustomerOrders()
    {
        if (!HasData())
        {
            return true;
        }

        string customer = ReadString("Ім'я клієнта: ");

        List<OrderStatusRow> rows = BuildOrderReport()
            .Where(r => r.Customer.Equals(customer, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (!rows.Any())
        {
            Console.WriteLine("Замовлень не знайдено.");
            return true;
        }

        foreach (OrderStatusRow r in rows)
        {
            Console.WriteLine($"{r.OrderId}  {r.TrackingNumber,-8} {r.Status,-16} {r.City}");
        }

        return true;
    }

    static async Task<bool> HandleSaveReportAsync()
    {
        if (!HasData())
        {
            return true;
        }

        List<OrderStatusRow> report = BuildOrderReport().ToList();
        string json = JsonSerializer.Serialize(report, _jsonOptions);

        try
        {
            await File.WriteAllTextAsync("report.json", json);
            Console.WriteLine("Звіт збережено у файл report.json");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Не вдалося зберегти звіт: {ex.Message}");
        }

        return true;
    }

    // GroupJoin на відміну від Join зберігає замовлення, для яких не знайдено посилку (LEFT JOIN).
    static IEnumerable<OrderStatusRow> BuildOrderReport() =>
        _orders
            .GroupJoin(_parcels,
                       order => order.TrackingNumber,
                       parcel => parcel.TrackingNumber,
                       (order, found) => new { order, parcel = found.FirstOrDefault() })
            .Select(x => new OrderStatusRow(
                x.order.OrderId,
                x.order.Customer,
                x.order.TrackingNumber,
                x.parcel?.Status ?? StatusUnknown,
                x.parcel?.City ?? "—"))
            .OrderBy(r => r.OrderId);

    // === Допоміжні методи ===

    static bool HasData()
    {
        if (_parcels.Count > 0)
        {
            return true;
        }

        Console.WriteLine("Немає даних. Спочатку завантажте їх (пункт 1 або 2).");
        return false;
    }

    static string ReadString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Рядок не може бути порожнім.");
        }
    }

    static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Некоректне значення. Введіть ціле число від {min} до {max}.");
        }
    }
}
