using System.Globalization;
using System.Text;

namespace Lab3_Pilinovskyi;

enum OrderStatus
{
    New,
    Paid,
    Shipped,
    Delivered
}

class Order
{
    private decimal _amount;

    public int Id { get; }

    public decimal Amount
    {
        get => _amount;
        set => _amount = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Сума замовлення має бути більшою за нуль.");
    }

    public OrderStatus Status { get; internal set; }

    public Order(int id, decimal amount, OrderStatus status = OrderStatus.New)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Номер замовлення має бути додатним.");
        }

        Id = id;
        Amount = amount;
        Status = status;
    }

    public override string ToString() => $"№{Id}, {Amount:F2} грн, {Status}";
}

class OrderStatusChangedEventArgs : EventArgs
{
    public int OrderId { get; }
    public OrderStatus OldStatus { get; }
    public OrderStatus NewStatus { get; }

    public OrderStatusChangedEventArgs(int orderId, OrderStatus oldStatus, OrderStatus newStatus)
    {
        OrderId = orderId;
        OldStatus = oldStatus;
        NewStatus = newStatus;
    }
}

class OverflowEventArgs<T> : EventArgs where T : class
{
    public T RejectedItem { get; }
    public int Capacity { get; }

    public OverflowEventArgs(T rejectedItem, int capacity)
    {
        RejectedItem = rejectedItem;
        Capacity = capacity;
    }
}

// Узагальнене сховище з обмеженою місткістю та методами, що приймають делегати.
class Repository<T> where T : class
{
    private readonly List<T> _items = new();

    public int Capacity { get; }
    public int Count => _items.Count;
    public IReadOnlyList<T> Items => _items;

    public event EventHandler<OverflowEventArgs<T>>? OnOverflow;

    public Repository(int capacity)
    {
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Місткість має бути додатною.");
        }

        Capacity = capacity;
    }

    public bool Add(T item)
    {
        if (_items.Count >= Capacity)
        {
            OnOverflow?.Invoke(this, new OverflowEventArgs<T>(item, Capacity));
            return false;
        }

        _items.Add(item);
        return true;
    }

    public List<T> FindAll(Predicate<T> match)
    {
        List<T> result = new();

        foreach (T item in _items)
        {
            if (match(item))
            {
                result.Add(item);
            }
        }

        return result;
    }

    public T? Find(Predicate<T> match) => _items.Find(match);

    public List<TResult> Select<TResult>(Func<T, TResult> selector)
    {
        List<TResult> result = new();

        foreach (T item in _items)
        {
            result.Add(selector(item));
        }

        return result;
    }

    public void ForEach(Action<T> action)
    {
        foreach (T item in _items)
        {
            action(item);
        }
    }
}

class OrderProcessor
{
    private readonly Repository<Order> _orders;

    public event EventHandler<OrderStatusChangedEventArgs>? OrderStatusChanged;

    public OrderProcessor(Repository<Order> orders)
    {
        _orders = orders;
    }

    public bool ChangeStatus(Order order, OrderStatus newStatus)
    {
        if (order.Status == newStatus)
        {
            return false; // фактичної зміни немає — подія не виникає
        }

        OrderStatus oldStatus = order.Status;
        order.Status = newStatus;
        OnOrderStatusChanged(new OrderStatusChangedEventArgs(order.Id, oldStatus, newStatus));
        return true;
    }

    public List<Order> FindAll(Predicate<Order> match) => _orders.FindAll(match);

    protected virtual void OnOrderStatusChanged(OrderStatusChangedEventArgs e)
    {
        OrderStatusChanged?.Invoke(this, e);
    }
}

class Program
{
    private const int RepositoryCapacity = 6;

    // Класичний іменований метод — для порівняння з лямбда-виразом.
    static bool IsPaid(Order order)
    {
        return order.Status == OrderStatus.Paid;
    }

    // Підписник 1: класичний іменований обробник («лог»).
    static void LogHandler(object? sender, OrderStatusChangedEventArgs e)
    {
        Console.WriteLine($"[LOG] Замовлення №{e.OrderId}: {e.OldStatus} -> {e.NewStatus}");
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Repository<Order> repository = new(RepositoryCapacity);
        repository.OnOverflow += (sender, e) =>
            Console.WriteLine($"[УВАГА] Сховище заповнене (максимум {e.Capacity}). " +
                              $"Замовлення №{e.RejectedItem.Id} не додано.");

        repository.Add(new Order(101, 1250.50m));
        repository.Add(new Order(102, 3400m, OrderStatus.Paid));
        repository.Add(new Order(103, 799.99m, OrderStatus.Shipped));
        repository.Add(new Order(104, 15200m, OrderStatus.Delivered));
        repository.Add(new Order(105, 560m, OrderStatus.Paid));

        OrderProcessor processor = new(repository);

        // Підписник 1 — іменований метод, підписник 2 — лямбда-вираз («email-заглушка»).
        processor.OrderStatusChanged += LogHandler;
        processor.OrderStatusChanged += (sender, e) =>
        {
            if (e.NewStatus == OrderStatus.Shipped)
            {
                Console.WriteLine($"[EMAIL] Email надіслано клієнту: замовлення #{e.OrderId} відправлено");
            }
            else
            {
                Console.WriteLine($"[EMAIL] Email надіслано клієнту: статус замовлення #{e.OrderId} — {e.NewStatus}");
            }
        };

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n=== Система сповіщень інтернет-магазину ===");
            Console.WriteLine("1. Показати всі замовлення");
            Console.WriteLine("2. Додати замовлення");
            Console.WriteLine("3. Змінити статус замовлення");
            Console.WriteLine("4. Знайти замовлення за статусом");
            Console.WriteLine("5. Порівняння: оплачені замовлення (метод і лямбда)");
            Console.WriteLine("6. Статистика сум замовлень");
            Console.WriteLine("0. Вихід");

            int choice = ReadInt("Ваш вибір: ", 0, 6);

            switch (choice)
            {
                case 1:
                    HandleShowAll(repository);
                    break;
                case 2:
                    HandleAddOrder(repository);
                    break;
                case 3:
                    HandleChangeStatus(repository, processor);
                    break;
                case 4:
                    HandleFindByStatus(processor);
                    break;
                case 5:
                    HandleCompare(processor);
                    break;
                case 6:
                    HandleStatistics(repository);
                    break;
                case 0:
                    isRunning = false;
                    break;
            }
        }

        Console.WriteLine("Роботу завершено.");
    }

    static void PrintOrders(IReadOnlyCollection<Order> orders)
    {
        if (orders.Count == 0)
        {
            Console.WriteLine("Замовлень не знайдено.");
            return;
        }

        Console.WriteLine($"{"№",-8}{"Сума, грн",15}  {"Статус",-10}");
        Console.WriteLine(new string('-', 35));

        foreach (Order order in orders)
        {
            Console.WriteLine($"{order.Id,-8}{order.Amount,15:F2}  {order.Status,-10}");
        }
    }

    static void HandleShowAll(Repository<Order> repository)
    {
        Console.WriteLine($"Замовлень у сховищі: {repository.Count} з {repository.Capacity}");
        PrintOrders(repository.Items.ToList());
    }

    static void HandleAddOrder(Repository<Order> repository)
    {
        int id = ReadInt("Номер замовлення: ", 1);

        if (repository.Find(o => o.Id == id) is not null)
        {
            Console.WriteLine($"Замовлення з номером {id} уже існує.");
            return;
        }

        decimal amount = ReadDecimal("Сума замовлення: ", 0.01m);

        if (repository.Add(new Order(id, amount)))
        {
            Console.WriteLine("Замовлення додано зі статусом New.");
        }
    }

    static void HandleChangeStatus(Repository<Order> repository, OrderProcessor processor)
    {
        int id = ReadInt("Номер замовлення: ", 1);
        Order? order = repository.Find(o => o.Id == id);

        if (order is null)
        {
            Console.WriteLine($"Замовлення з номером {id} не знайдено.");
            return;
        }

        Console.WriteLine($"Поточний статус: {order.Status}");
        OrderStatus newStatus = ReadStatus("Новий статус (New, Paid, Shipped, Delivered): ");

        if (!processor.ChangeStatus(order, newStatus))
        {
            Console.WriteLine($"Статус уже {newStatus} — зміну не виконано, подію не викликано.");
        }
    }

    static void HandleFindByStatus(OrderProcessor processor)
    {
        OrderStatus status = ReadStatus("Шукати за статусом (New, Paid, Shipped, Delivered): ");
        List<Order> found = processor.FindAll(o => o.Status == status);

        Console.WriteLine($"Знайдено замовлень зі статусом {status}: {found.Count}");
        PrintOrders(found);
    }

    static void HandleCompare(OrderProcessor processor)
    {
        // Варіант 1: класичний іменований метод.
        List<Order> byMethod = processor.FindAll(new Predicate<Order>(IsPaid));

        // Варіант 2: лямбда-вираз.
        List<Order> byLambda = processor.FindAll(o => o.Status == OrderStatus.Paid);

        Console.WriteLine($"Іменований метод IsPaid: {byMethod.Count} шт.");
        Console.WriteLine($"Лямбда-вираз:            {byLambda.Count} шт.");
        Console.WriteLine(byMethod.SequenceEqual(byLambda)
            ? "Результати збігаються."
            : "Результати відрізняються.");
    }

    static void HandleStatistics(Repository<Order> repository)
    {
        Func<Order, decimal> getAmount = o => o.Amount;
        decimal total = repository.Select(getAmount).Sum();

        Console.WriteLine($"Загальна сума замовлень: {total:F2} грн");

        foreach (OrderStatus status in Enum.GetValues<OrderStatus>())
        {
            int count = repository.FindAll(o => o.Status == status).Count;
            Console.WriteLine($"  {status,-10} {count} шт.");
        }

        Console.Write("Номери замовлень: ");
        repository.ForEach(o => Console.Write(o.Id + " "));
        Console.WriteLine();
    }

    static OrderStatus ReadStatus(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (Enum.TryParse(input, true, out OrderStatus status) && Enum.IsDefined(status))
            {
                return status;
            }

            Console.WriteLine("Некоректний статус. Допустимі значення: New, Paid, Shipped, Delivered.");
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

            Console.WriteLine("Некоректне значення. Введіть ціле число у дозволеному діапазоні.");
        }
    }
}
