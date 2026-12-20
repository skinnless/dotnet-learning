List<int> gameResults = new List<int>();
while (true)
{
    int result = PlayRound();
    gameResults.Add(result);
    if (result != -1)
    {
        Console.WriteLine($"Won in {result} attempts");
    }
    else
    {
        Console.WriteLine("Lost");
    }
    Console.Write("Play again? (y/n) ");
    string? selectedOption = Console.ReadLine();
    if (selectedOption != "y")
    {
        ShowStatistics(gameResults);
        break;
    }
}


static void PrintRemainingAttempts(int max, int current)
{
    Console.WriteLine($"You have {max - current} attempts!");
}

static int PlayRound()
{
    const int maxAttemptsCount = 7;
    int secretNumber = Random.Shared.Next(1, 101);
    int currentAttemptNumber = 1;
    while (true)
    {
        if (currentAttemptNumber > maxAttemptsCount)
        {
            Console.WriteLine("You've lost! Better luck next time!");
            Console.WriteLine($"Secret number is: {secretNumber}");
            return -1;  // -1 is returned as a defeat code
        }
        Console.Write("Enter your guess: ");
        string? rawGuess = Console.ReadLine();
        bool isNumberValid = int.TryParse(rawGuess, out int guess);
        if (isNumberValid && guess >= 1 && guess <= 100)
        {
            
            if (guess == secretNumber)
            {
                Console.WriteLine("You nailed it!");
                return currentAttemptNumber;
            }
            
            string message = (guess > secretNumber) ? "Too high!" : "Too low!";
            Console.WriteLine(message);
            PrintRemainingAttempts(maxAttemptsCount, currentAttemptNumber);
            currentAttemptNumber++;
            
        }
        else
        {
            Console.WriteLine("Error: incorrect input.");
            Console.WriteLine("Please enter a number between 1 and 100");
            // Wrong input does not use limit
        }
    }
}

static void ShowStatistics(List<int> results)
{
    Console.WriteLine($"Total number of parties: {results.Count}");
    int minAttempts = 8;
    int wonGamesCount = 0;
    foreach (int result in results)
    {
        if (result == -1)
        {
            continue;
        }
        wonGamesCount++;
        if (result < minAttempts)
        {
            minAttempts = result;
        }
    }

    if (minAttempts != 8)
    {
        Console.WriteLine($"Best result: {minAttempts}");
    }

    if (wonGamesCount != 0)
    {
        Console.WriteLine($"Parties won: {wonGamesCount}");
    }
    else
    {
        Console.WriteLine("No won games :(");
    }
}