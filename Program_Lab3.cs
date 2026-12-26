using System.Globalization;
using System.Text;

namespace Lab3_Pilinovskyi;

interface IHasAmount
{
    decimal Amount { get; }
}

class Expense : IHasAmount
{
    public string Category { get; }
    public string Shop { get; }
    public DateTime Date { get; }
    public decimal Amount { get; }

    public Expense(string category, string shop, decimal amount, DateTime? date = null)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            throw new ArgumentException("Категорія не може бути порожньою.", nameof(category));
        }

        if (string.IsNullOrWhiteSpace(shop))
        {
            throw new ArgumentException("Назва магазину не може бути порожньою.", nameof(shop));
        }

        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Сума має бути більшою за нуль.");
        }

        Category = category.Trim();
        Shop = shop.Trim();
        Amount = amount;
        Date = date ?? DateTime.Today;
    }

    public override string ToString() =>
        $"{Date:yyyy-MM-dd}  {Category,-12} {Shop,-12} {Amount,10:F2} грн";
}

class BudgetExceededEventArgs<T> : EventArgs where T : IHasAmount
{
    public T Item { get; }
    public decimal Total { get; }
    public decimal Budget { get; }

    public BudgetExceededEventArgs(T item, decimal total, decimal budget)
    {
        Item = item;
        Total = total;
        Budget = budget;
    }
}

// Узагальнений журнал витрат: T має реалізовувати IHasAmount.
class ExpenseLog<T> where T : IHasAmount
{
    private readonly List<T> _items = new();
    private Func<T, string?>? _grouping;

    public decimal Budget { get; }
    public IReadOnlyList<T> Items => _items;

    public event EventHandler<BudgetExceededEventArgs<T>>? BudgetExceeded;

    public ExpenseLog(decimal budget)
    {
        if (budget <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(budget), "Бюджет має бути додатним.");
        }

        Budget = budget;
    }

    public void Add(T item)
    {
        _items.Add(item);

        decimal total = GetTotal();

        if (total > Budget)
        {
            OnBudgetExceeded(new BudgetExceededEventArgs<T>(item, total, Budget));
        }
    }

    public decimal GetTotal()
    {
        decimal total = 0;

        foreach (T item in _items)
        {
            total += item.Amount;
        }

        return total;
    }

    // Необов'язкове правило: null скасовує групування.
    public void SetGrouping(Func<T, string?>? grouping)
    {
        _grouping = grouping;
    }

    public Dictionary<string, decimal> GetReport()
    {
        Dictionary<string, decimal> report = new();

        foreach (T item in _items)
        {
            string key = _grouping?.Invoke(item) ?? "Усього";
            report[key] = report.GetValueOrDefault(key) + item.Amount;
        }

        return report;
    }

    public void ForEach(Action<T> action)
    {
        foreach (T item in _items)
        {
            action(item);
        }
    }

    protected virtual void OnBudgetExceeded(BudgetExceededEventArgs<T> e)
    {
        BudgetExceeded?.Invoke(this, e);
    }
}

class Program
{
    private const decimal Budget = 2000m;

    // Підписник 1: іменований метод — виводить попередження.
    static void WarnHandler(object? sender, BudgetExceededEventArgs<Expense> e)
    {
        Console.WriteLine($"Увага! Витрачено {e.Total:F2} грн із бюджету {e.Budget:F2} грн");
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        ExpenseLog<Expense> log = new(Budget);
        List<Expense> overBudget = new();

        log.Add(new Expense("Їжа", "АТБ", 450m, new DateTime(2026, 10, 5)));
        log.Add(new Expense("Транспорт", "Uklon", 300m, new DateTime(2026, 10, 12)));
        log.Add(new Expense("Їжа", "Сільпо", 520m, new DateTime(2026, 11, 3)));
        log.Add(new Expense("Одяг", "Zara", 650m, new DateTime(2026, 11, 15)));

        // Підписник 1 — іменований метод, підписник 2 — лямбда-вираз.
        log.BudgetExceeded += WarnHandler;
        log.BudgetExceeded += (sender, e) => overBudget.Add(e.Item);

        string groupingName = "без групування";
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine($"\n=== Облік витрат (бюджет: {Budget:F2} грн) ===");
            Console.WriteLine("1. Вихід");
            Console.WriteLine("2. Додати витрату");
            Console.WriteLine("3. Показати всі витрати");
            Console.WriteLine("4. Показати звіт за поточним групуванням");
            Console.WriteLine("5. Обрати групування");
            Console.WriteLine("6. Показати покупки понад бюджет");

            int choice = ReadInt("Ваш вибір: ", 1, 6);

            switch (choice)
            {
                case 1:
                    isRunning = false;
                    break;
                case 2:
                    HandleAdd(log);
                    break;
                case 3:
                    HandleShowAll(log);
                    break;
                case 4:
                    HandleReport(log, groupingName);
                    break;
                case 5:
                    groupingName = HandleChooseGrouping(log, groupingName);
                    break;
                case 6:
                    HandleOverBudget(overBudget);
                    break;
            }
        }

        Console.WriteLine("Роботу завершено.");
    }

    static void HandleAdd(ExpenseLog<Expense> log)
    {
        string category = ReadString("Категорія: ");
        string shop = ReadString("Магазин: ");
        decimal amount = ReadDecimal("Сума: ", 0.01m);

        log.Add(new Expense(category, shop, amount));
        Console.WriteLine("Витрату додано.");
    }

    static void HandleShowAll(ExpenseLog<Expense> log)
    {
        if (log.Items.Count == 0)
        {
            Console.WriteLine("Витрат ще немає.");
            return;
        }

        log.ForEach(e => Console.WriteLine(e));
        Console.WriteLine($"Усього: {log.GetTotal():F2} грн із {log.Budget:F2} грн");
    }

    static void HandleReport(ExpenseLog<Expense> log, string groupingName)
    {
        Console.WriteLine($"Звіт ({groupingName})");

        foreach (KeyValuePair<string, decimal> row in log.GetReport().OrderBy(r => r.Key))
        {
            Console.WriteLine($"{row.Key}: {row.Value:F2} грн");
        }
    }

    static string HandleChooseGrouping(ExpenseLog<Expense> log, string current)
    {
        Console.WriteLine("1. Без групування");
        Console.WriteLine("2. За категорією");
        Console.WriteLine("3. За магазином");
        Console.WriteLine("4. За місяцем");

        int choice = ReadInt("Групування: ", 1, 4);

        switch (choice)
        {
            case 1:
                log.SetGrouping(null);
                return "без групування";
            case 2:
                log.SetGrouping(e => e.Category);
                return "за категорією";
            case 3:
                log.SetGrouping(e => e.Shop);
                return "за магазином";
            case 4:
                log.SetGrouping(e => e.Date.ToString("yyyy-MM", CultureInfo.InvariantCulture));
                return "за місяцем";
            default:
                return current;
        }
    }

    static void HandleOverBudget(List<Expense> overBudget)
    {
        if (overBudget.Count == 0)
        {
            Console.WriteLine("Покупок понад бюджет немає.");
            return;
        }

        Console.WriteLine("Покупки, зроблені понад бюджет:");
        overBudget.ForEach(e => Console.WriteLine(e));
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

    static decimal ReadDecimal(string prompt, decimal min)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Replace(',', '.');

            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value)
                && value >= min)
            {
                return value;
            }

            Console.WriteLine($"Некоректне значення. Введіть число не менше {min.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    static int ReadInt(string prompt, int min, int max)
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
