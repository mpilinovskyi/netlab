const byte maxAttempts = 10;
List<int> games = new List<int>();

Random rand = new Random();

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("1. Start Game");
    Console.WriteLine("2. Watch Games results");
    Console.WriteLine("3. Exit");
    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            games.Add(StartGame(maxAttempts));
            break;
        case "2":
            WatchGamesResults(games);
            break;
        case "3":
            Console.WriteLine("Exiting the game. Goodbye!");
            isRunning = false;
            return;
        default:
            Console.WriteLine("\n!!! Invalid choice. Please select 1, 2, or 3. !!!\n");
            break;
    }
}

int StartGame(byte maxAttempts)
{
    int number = rand.Next(1, 1000);

    byte attemptsLeft = maxAttempts;
    while (true)
    {
        Console.WriteLine("\nGuess a number between 1 and 1000:");
        string input = Console.ReadLine();
        if (!int.TryParse(input, out int guess))
        {
            Console.WriteLine("Please enter a valid number.");
            continue;
        }
        if (guess < 1 || guess > 1000)
        {
            Console.WriteLine("Your guess is out of range. Please guess between 1 and 1000.");
            continue;
        }
        if (guess == number)
        {
            Console.WriteLine($"\nCongratulations! You've guessed the correct number with {10 - attemptsLeft} attempts!\n");
            break;
        }
        else if (guess < number)
        {
            Console.WriteLine("\nToo low! Try again.");
            Console.WriteLine("Attempts left: " + (attemptsLeft - 1));
        }
        else
        {
            Console.WriteLine("\nToo high! Try again.");
            Console.WriteLine("Attempts left: " + (attemptsLeft - 1));
        }
        attemptsLeft--;

        if (attemptsLeft == 0)
        {
            Console.WriteLine($"\nSorry, you've used all your attempts. The correct number was {number}./n");
            break;
        }
    }
    return attemptsLeft;
}

int WatchGamesResults(List<int> games)
{
    int bestScore = 0;
    float total = 0;

    if (games.Count == 0)
    {
        Console.WriteLine("\nNo games have been played yet.");
        return 0;
    }
    Console.WriteLine("\nGame Results:");

    for (int i = 0; i < games.Count; i++)
    {
        if (games[i] == 0)
        {
            Console.WriteLine($"Game {i + 1}: No attempts left, you lost.");
        }
        else
        {
            Console.WriteLine($"Game {i + 1}: Attempts used - {10 - games[i]}, you won!");
            total = total + (10 - games[i]);
            if (games[i] > bestScore)
            {
                bestScore = games[i];
            }
        }
    }
    Console.WriteLine($"\nBest score (less attempts used): {10 - bestScore}");
    Console.WriteLine($"Average attempts used for session: {total / games.Count:F2}\n");
    return games.Count;
}
