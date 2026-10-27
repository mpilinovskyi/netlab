using System.Globalization;
using System.Text;

namespace Lab4_Pilinovskyi;

record Book(string Title, string Author, string Genre, int Year);

record Author(string Name, string Country);

class Program
{
    static readonly List<Book> Books = new()
    {
        new("Кобзар", "Тарас Шевченко", "Поезія", 1840),
        new("Intermezzo", "Михайло Коцюбинський", "Проза", 1909),
        new("Тіні забутих предків", "Михайло Коцюбинський", "Проза", 1911),
        new("Лісова пісня", "Леся Українка", "Драма", 1911),
        new("Contra spem spero", "Леся Українка", "Поезія", 1890),
        new("Захар Беркут", "Іван Франко", "Історичний роман", 1883),
        new("Перехресні стежки", "Іван Франко", "Проза", 1900),
        new("Мойсей", "Іван Франко", "Поезія", 1905),
        new("Собор", "Олесь Гончар", "Проза", 1968),
        new("Прапороносці", "Олесь Гончар", "Історичний роман", 1946),
        new("Тронка", "Олесь Гончар", "Проза", 1963),
        new("Fahrenheit 451", "Рей Бредбері", "Фантастика", 1953),
        new("Марсіанські хроніки", "Рей Бредбері", "Фантастика", 1950),
        new("Вино з кульбаб", "Рей Бредбері", "Проза", 1957),
        new("1984", "Джордж Орвелл", "Фантастика", 1949),
        new("Колгосп тварин", "Джордж Орвелл", "Проза", 1945),
        new("Гобіт", "Дж. Р. Р. Толкін", "Фентезі", 1937),
        new("Володар перснів", "Дж. Р. Р. Толкін", "Фентезі", 1954),
        new("Сильмарильйон", "Дж. Р. Р. Толкін", "Фентезі", 1977),
        new("Гаррі Поттер і філософський камінь", "Дж. К. Роулінг", "Фентезі", 1997),
        new("Гаррі Поттер і таємна кімната", "Дж. К. Роулінг", "Фентезі", 1998),
        new("Музей покинутих секретів", "Оксана Забужко", "Проза", 2009),
        new("Сестро, сестро", "Оксана Забужко", "Проза", 2003),
        new("Казка про калинову сопілку", "Іван Франко", "Проза", 1898)
    };

    static readonly List<Author> Authors = new()
    {
        new("Тарас Шевченко", "Україна"),
        new("Михайло Коцюбинський", "Україна"),
        new("Леся Українка", "Україна"),
        new("Іван Франко", "Україна"),
        new("Олесь Гончар", "Україна"),
        new("Оксана Забужко", "Україна"),
        new("Рей Бредбері", "США"),
        new("Джордж Орвелл", "Велика Британія"),
        new("Дж. Р. Р. Толкін", "Велика Британія"),
        new("Дж. К. Роулінг", "Велика Британія"),
    };

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n=== Книги бібліотеки та автори ===");
            Console.WriteLine("1. Усі книги");
            Console.WriteLine("2. Кількість книг за жанрами");
            Console.WriteLine("3. Автори з двома й більше книгами");
            Console.WriteLine("4. Книги, видані після вказаного року");
            Console.WriteLine("5. Найпопулярніший жанр");
            Console.WriteLine("6. Книги з країною автора (Join)");
            Console.WriteLine("7. Статистика за роками видання");
            Console.WriteLine("8. Перевірка жанру та років (Any / All)");
            Console.WriteLine("9. Порівняння методного та query-синтаксису");
            Console.WriteLine("10. Зберегти звіт у файл");
            Console.WriteLine("0. Вихід");

            int choice = ReadInt("Ваш вибір: ", 0, 10);

            switch (choice)
            {
                case 1: ShowAll(); break;
                case 2: ShowGenreCounts(); break;
                case 3: ShowAuthorsWithManyBooks(); break;
                case 4: ShowBooksAfterYear(); break;
                case 5: ShowMostPopularGenre(); break;
                case 6: ShowBooksWithCountry(); break;
                case 7: ShowYearStatistics(); break;
                case 8: ShowAnyAll(); break;
                case 9: ShowSyntaxComparison(); break;
                case 10: SaveReport(); break;
                case 0: isRunning = false; break;
            }
        }

        Console.WriteLine("Роботу завершено.");
    }

    // Запит 1: GroupBy + Select (проєкція в анонімний тип) + OrderByDescending / ThenBy.
    static IEnumerable<(string Genre, int Count)> GetGenreCounts() =>
        Books.GroupBy(b => b.Genre)
             .Select(g => new { Genre = g.Key, Count = g.Count() })
             .OrderByDescending(x => x.Count)
             .ThenBy(x => x.Genre)
             .Select(x => (x.Genre, x.Count));

    // Запит 2: GroupBy за автором + Where(g => g.Count() >= 2).
    static IEnumerable<(string Author, int Count)> GetAuthorsWithManyBooks(int minCount = 2) =>
        Books.GroupBy(b => b.Author)
             .Where(g => g.Count() >= minCount)
             .OrderByDescending(g => g.Count())
             .ThenBy(g => g.Key)
             .Select(g => (g.Key, g.Count()));

    // Запит 3: Where + OrderBy + ThenBy.
    static List<Book> GetBooksAfterYear(int year) =>
        Books.Where(b => b.Year > year)
             .OrderBy(b => b.Year)
             .ThenBy(b => b.Title)
             .ToList();

    // Запит 4: окремий агрегатний запит — OrderByDescending(...).First().
    static (string Genre, int Count) GetMostPopularGenre()
    {
        var top = Books.GroupBy(b => b.Genre)
                       .Select(g => new { Genre = g.Key, Count = g.Count() })
                       .OrderByDescending(x => x.Count)
                       .First();

        return (top.Genre, top.Count);
    }

    static void PrintBooks(IEnumerable<Book> books)
    {
        List<Book> list = books.ToList();

        if (list.Count == 0)
        {
            Console.WriteLine("Книг не знайдено (порожній результат).");
            return;
        }

        foreach (Book b in list)
        {
            Console.WriteLine($"{b.Year,5}  {b.Title,-42} {b.Author,-24} {b.Genre}");
        }

        Console.WriteLine($"Разом: {list.Count}");
    }

    static void ShowAll()
    {
        PrintBooks(Books.OrderBy(b => b.Author).ThenBy(b => b.Year));
    }

    static void ShowGenreCounts()
    {
        foreach (var (genre, count) in GetGenreCounts())
        {
            Console.WriteLine($"{genre,-18} {count}");
        }
    }

    static void ShowAuthorsWithManyBooks()
    {
        foreach (var (author, count) in GetAuthorsWithManyBooks())
        {
            Console.WriteLine($"{author,-26} {count} кн.");
        }
    }

    static void ShowBooksAfterYear()
    {
        int year = ReadInt("Рік: ", 0, 3000);
        PrintBooks(GetBooksAfterYear(year));
    }

    static void ShowMostPopularGenre()
    {
        var (genre, count) = GetMostPopularGenre();
        Console.WriteLine($"Найпопулярніший жанр: {genre} ({count} кн.)");
    }

    // Запит 5: Join двох колекцій, проєкція в анонімний тип.
    static void ShowBooksWithCountry()
    {
        var query = Books.Join(Authors,
                               book => book.Author,
                               author => author.Name,
                               (book, author) => new { book.Title, book.Author, author.Country })
                         .OrderBy(x => x.Country)
                         .ThenBy(x => x.Author)
                         .Take(10);

        Console.WriteLine("Перші 10 книг (за країною та автором):");

        foreach (var x in query)
        {
            Console.WriteLine($"{x.Country,-16} {x.Author,-24} {x.Title}");
        }
    }

    // Запит 6: Count, Min, Max, Average, Sum.
    static void ShowYearStatistics()
    {
        Console.WriteLine($"Кількість книг:    {Books.Count}");
        Console.WriteLine($"Найстаріша:        {Books.Min(b => b.Year)}");
        Console.WriteLine($"Найновіша:         {Books.Max(b => b.Year)}");
        Console.WriteLine($"Середній рік:      {Books.Average(b => b.Year):F1}");
        Console.WriteLine($"Сума кількостей за жанрами: {GetGenreCounts().Sum(x => x.Count)}");
    }

    // Запит 7: Any / All.
    static void ShowAnyAll()
    {
        string genre = ReadString("Жанр: ");
        int year = ReadInt("Рік: ", 0, 3000);

        bool hasGenre = Books.Any(b => b.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase));
        bool allAfter = Books.All(b => b.Year > year);

        Console.WriteLine($"Є книги жанру «{genre}»: {(hasGenre ? "так" : "ні")}");
        Console.WriteLine($"Усі книги видано після {year} року: {(allAfter ? "так" : "ні")}");
    }

    // Запити 8–9 у query-синтаксисі — ті самі завдання, що й у методному синтаксисі.
    static void ShowSyntaxComparison()
    {
        var genresQuery =
            from b in Books
            group b by b.Genre into g
            orderby g.Count() descending, g.Key
            select (Genre: g.Key, Count: g.Count());

        var authorsQuery =
            from b in Books
            group b by b.Author into g
            where g.Count() >= 2
            orderby g.Count() descending, g.Key
            select (Author: g.Key, Count: g.Count());

        bool sameGenres = genresQuery.SequenceEqual(GetGenreCounts());
        bool sameAuthors = authorsQuery.SequenceEqual(GetAuthorsWithManyBooks());

        Console.WriteLine("Жанри (query-синтаксис):");

        foreach (var x in genresQuery)
        {
            Console.WriteLine($"  {x.Genre,-18} {x.Count}");
        }

        Console.WriteLine($"Збігається з методним синтаксисом (жанри): {(sameGenres ? "так" : "ні")}");
        Console.WriteLine($"Збігається з методним синтаксисом (автори): {(sameAuthors ? "так" : "ні")}");
    }

    static void SaveReport()
    {
        List<string> lines = new() { "ЗВІТ: Книги бібліотеки та автори", "", "Кількість книг за жанрами:" };
        lines.AddRange(GetGenreCounts().Select(x => $"  {x.Genre}: {x.Count}"));
        lines.Add("");
        lines.Add("Автори з двома й більше книгами:");
        lines.AddRange(GetAuthorsWithManyBooks().Select(x => $"  {x.Author}: {x.Count}"));
        lines.Add("");
        var top = GetMostPopularGenre();
        lines.Add($"Найпопулярніший жанр: {top.Genre} ({top.Count})");

        File.WriteAllLines("report.txt", lines, Encoding.UTF8);

        string csv = "Genre;Count" + Environment.NewLine +
                     string.Join(Environment.NewLine, GetGenreCounts().Select(x => $"{x.Genre};{x.Count}"));
        File.WriteAllText("report.csv", csv, Encoding.UTF8);

        Console.WriteLine($"Звіт збережено: {Path.GetFullPath("report.txt")} та report.csv");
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

            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Некоректне значення. Введіть ціле число від {min} до {max}.");
        }
    }
}
