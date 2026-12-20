
int result = PlayRound();
if (result != -1)
{
    Console.WriteLine($"Won in {result} attempts");
}
else
{
    Console.WriteLine("Lost");
}

static void PrintRemainingAttempts(int max, int current)
{
    Console.WriteLine($"You have {max - current} attempts!");
}

static int PlayRound()
{
    const int maxAttemptsCount = 7;
    int secretNumber = Random.Shared.Next(1, 101);
    Console.WriteLine(secretNumber);  // temporarily displaying for testing purposes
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
            if (guess > secretNumber)
            {
                Console.WriteLine("Too high!");
                PrintRemainingAttempts(maxAttemptsCount, currentAttemptNumber);
                currentAttemptNumber++;
            }
            else if (guess < secretNumber)
            {
                Console.WriteLine("Too low!");
                PrintRemainingAttempts(maxAttemptsCount, currentAttemptNumber);
                currentAttemptNumber++;
            }
            else
            {
                Console.WriteLine("You nailed it!");
                return currentAttemptNumber;
            }
        }
        else
        {
            Console.WriteLine("Error: incorrect input.");
            Console.WriteLine("Please enter a number between 1 and 100");
            // Wrong input does not use limit
        }
    }
}