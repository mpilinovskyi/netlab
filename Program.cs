using System.Globalization;
using System.Text;

namespace BankAccounts;

// ============================================================
//  Власний виняток: недостатньо коштів / порушено дозволену межу
// ============================================================
class InsufficientFundsException : Exception
{
    public InsufficientFundsException() { }

    public InsufficientFundsException(string message) : base(message) { }

    public InsufficientFundsException(string message, Exception inner) : base(message, inner) { }
}

// ============================================================
//  Базовий клас
// ============================================================
abstract class BankAccount : IComparable<BankAccount>
{
    private string _owner = string.Empty;

    // Інкапсуляція: власник не може бути порожнім
    public string Owner
    {
        get => _owner;
        set => _owner = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Ім'я власника не може бути порожнім.")
            : value.Trim();
    }

    // Баланс змінюється лише через Deposit / Withdraw
    public decimal Balance { get; protected set; }

    public abstract string AccountType { get; }

    protected BankAccount(string owner, decimal initialBalance)
    {
        if (initialBalance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialBalance), "Початковий баланс не може бути від'ємним.");
        }

        Owner = owner;
        Balance = initialBalance;
    }

    // Спільний метод поповнення (перевизначення не потрібне)
    public void Deposit(decimal amount)
    {
        ValidateAmount(amount);
        Balance += amount;
    }

    // Базова реалізація: не можна зняти більше, ніж є на балансі
    public virtual void Withdraw(decimal amount)
    {
        ValidateAmount(amount);

        if (amount > Balance)
        {
            throw new InsufficientFundsException(
                $"Недостатньо коштів: запитано {amount:F2}, доступно {Balance:F2}.");
        }

        Balance -= amount;
    }

    protected static void ValidateAmount(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Сума має бути додатною.");
        }
    }

    // Максимальна сума, яку можна зняти зараз (для виводу інформації)
    public virtual decimal AvailableToWithdraw => Balance;

    public virtual void PrintInfo()
    {
        Console.WriteLine($"[{AccountType}] {Owner}: баланс = {Balance:F2}");
    }

    // Природний порядок — за балансом (за зростанням)
    public int CompareTo(BankAccount? other)
    {
        if (other is null)
        {
            return 1;
        }

        return Balance.CompareTo(other.Balance);
    }
}

// ============================================================
//  Ощадний рахунок
// ============================================================
class SavingsAccount : BankAccount
{
    private decimal _minimumBalance;

    public decimal MinimumBalance
    {
        get => _minimumBalance;
        set => _minimumBalance = value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Мінімальний залишок не може бути від'ємним.");
    }

    public override string AccountType => "Ощадний";

    public SavingsAccount(string owner, decimal initialBalance, decimal minimumBalance)
        : base(owner, initialBalance)
    {
        MinimumBalance = minimumBalance;

        if (initialBalance < MinimumBalance)
        {
            throw new ArgumentException("Початковий баланс не може бути меншим за мінімальний залишок.");
        }
    }

    // Перевантажений конструктор: мінімальний залишок за замовчуванням = 0
    public SavingsAccount(string owner, decimal initialBalance)
        : this(owner, initialBalance, 0m)
    {
    }

    public override decimal AvailableToWithdraw => Balance - MinimumBalance;

    public override void Withdraw(decimal amount)
    {
        ValidateAmount(amount);

        // Межа: баланс після зняття не може бути нижчим за MinimumBalance
        // (рівність дозволена)
        if (Balance - amount < MinimumBalance)
        {
            throw new InsufficientFundsException(
                $"Зняття порушує мінімальний залишок {MinimumBalance:F2}. " +
                $"Максимально можна зняти: {AvailableToWithdraw:F2}.");
        }

        Balance -= amount;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"    Мінімальний залишок: {MinimumBalance:F2}, доступно для зняття: {AvailableToWithdraw:F2}");
    }
}

// ============================================================
//  Поточний рахунок з овердрафтом
// ============================================================
class CheckingAccount : BankAccount
{
    private decimal _overdraftLimit;

    public decimal OverdraftLimit
    {
        get => _overdraftLimit;
        set => _overdraftLimit = value >= 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Ліміт овердрафту не може бути від'ємним.");
    }

    public override string AccountType => "Поточний";

    public CheckingAccount(string owner, decimal initialBalance, decimal overdraftLimit)
        : base(owner, initialBalance)
    {
        OverdraftLimit = overdraftLimit;
    }

    // Перевантажений конструктор: без овердрафту
    public CheckingAccount(string owner, decimal initialBalance)
        : this(owner, initialBalance, 0m)
    {
    }

    public override decimal AvailableToWithdraw => Balance + OverdraftLimit;

    public override void Withdraw(decimal amount)
    {
        ValidateAmount(amount);

        // Межа: баланс не може опуститись нижче -OverdraftLimit (рівність дозволена)
        if (Balance - amount < -OverdraftLimit)
        {
            throw new InsufficientFundsException(
                $"Перевищено ліміт овердрафту {OverdraftLimit:F2}. " +
                $"Максимально можна зняти: {AvailableToWithdraw:F2}.");
        }

        Balance -= amount;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($"    Ліміт овердрафту: {OverdraftLimit:F2}, доступно для зняття: {AvailableToWithdraw:F2}");
    }
}

// ============================================================
//  Програма з меню
// ============================================================
class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // Колекція базового типу, заповнена наперед (поліморфізм)
        List<BankAccount> accounts = new()
        {
            new SavingsAccount("Іваненко Іван", 10000m, 1000m),
            new CheckingAccount("Петренко Олена", 5000m, 2000m),
            new SavingsAccount("Коваль Марія", 25000m, 5000m),
            new CheckingAccount("Шевченко Андрій", 300m)
        };

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n=== Банківські рахунки ===");
            Console.WriteLine("1. Додати рахунок");
            Console.WriteLine("2. Поповнити рахунок");
            Console.WriteLine("3. Зняти кошти з рахунка");
            Console.WriteLine("4. Показати рахунки за спаданням балансу");
            Console.WriteLine("0. Вихід");

            int choice = ReadInt("Ваш вибір: ", 0, 4);

            switch (choice)
            {
                case 1:
                    HandleAddAccount(accounts);
                    break;
                case 2:
                    HandleDeposit(accounts);
                    break;
                case 3:
                    HandleWithdraw(accounts);
                    break;
                case 4:
                    HandleShowSorted(accounts);
                    break;
                case 0:
                    isRunning = false;
                    break;
            }
        }

        Console.WriteLine("Роботу завершено.");
    }

    // ---------- Пункти меню ----------

    static void HandleAddAccount(List<BankAccount> accounts)
    {
        try
        {
            Console.WriteLine("Тип рахунку: 1 - ощадний, 2 - поточний");
            int type = ReadInt("Ваш вибір: ", 1, 2);

            string owner = ReadString("Власник: ");
            decimal balance = ReadDecimal("Початковий баланс: ", min: 0m);

            BankAccount account;

            if (type == 1)
            {
                decimal minBalance = ReadDecimal("Мінімальний залишок: ", min: 0m);
                account = new SavingsAccount(owner, balance, minBalance);
            }
            else
            {
                decimal overdraft = ReadDecimal("Ліміт овердрафту: ", min: 0m);
                account = new CheckingAccount(owner, balance, overdraft);
            }

            accounts.Add(account);
            Console.WriteLine("Рахунок додано.");
        }
        catch (ArgumentException ex) // ArgumentOutOfRangeException теж сюди
        {
            Console.WriteLine($"Помилка даних: {ex.Message}");
        }
    }

    static void HandleDeposit(List<BankAccount> accounts)
    {
        BankAccount? account = SelectAccount(accounts);

        if (account is null)
        {
            return;
        }

        try
        {
            decimal amount = ReadDecimal("Сума поповнення: ");
            account.Deposit(amount);
            Console.WriteLine($"Рахунок поповнено. Новий баланс: {account.Balance:F2}");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }

    static void HandleWithdraw(List<BankAccount> accounts)
    {
        BankAccount? account = SelectAccount(accounts);

        if (account is null)
        {
            return;
        }

        try
        {
            decimal amount = ReadDecimal("Сума зняття: ");
            account.Withdraw(amount);
            Console.WriteLine($"Кошти знято. Новий баланс: {account.Balance:F2}");
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine($"Операцію відхилено: {ex.Message}");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
        catch (Exception ex) // запасний обробник
        {
            Console.WriteLine($"Непередбачена помилка: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Обробку операції зняття завершено.");
        }
    }

    static void HandleShowSorted(List<BankAccount> accounts)
    {
        if (accounts.Count == 0)
        {
            Console.WriteLine("Немає рахунків.");
            return;
        }

        // Копія, щоб не змінювати порядок основної колекції.
        // Sort() використовує CompareTo (за зростанням), тому для спадання міняємо аргументи місцями.
        List<BankAccount> sorted = new(accounts);
        sorted.Sort((a, b) => b.CompareTo(a));

        Console.WriteLine("\n--- Рахунки (за спаданням балансу) ---");

        // Поліморфізм: virtual/override через базовий тип
        foreach (BankAccount account in sorted)
        {
            account.PrintInfo();
        }
    }

    // ---------- Допоміжні методи ----------

    static BankAccount? SelectAccount(List<BankAccount> accounts)
    {
        if (accounts.Count == 0)
        {
            Console.WriteLine("Немає рахунків.");
            return null;
        }

        Console.WriteLine("\nСписок рахунків:");

        for (int i = 0; i < accounts.Count; i++)
        {
            Console.WriteLine($"{i + 1}. [{accounts[i].AccountType}] {accounts[i].Owner} — {accounts[i].Balance:F2}");
        }

        int index = ReadInt("Номер рахунку: ", 1, accounts.Count);
        return accounts[index - 1];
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

    static decimal ReadDecimal(string prompt, decimal min = decimal.MinValue)
    {
        while (true)
        {
            Console.Write(prompt);
            // Приймаємо і крапку, і кому як роздільник
            string? input = Console.ReadLine()?.Replace(',', '.');

            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value)
                && value >= min)
            {
                return value;
            }

            Console.WriteLine(min == decimal.MinValue
                ? "Некоректне значення. Введіть число."
                : $"Некоректне значення. Введіть число не менше {min}.");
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
