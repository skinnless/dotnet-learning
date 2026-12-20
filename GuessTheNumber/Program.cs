const int maxAttemptsCount = 7;
int secretNumber = Random.Shared.Next(1, 101);
Console.WriteLine(secretNumber);  // temporarily displaying for testing purposes
int attemptsCount = 1;
while (true)
{
    if (attemptsCount > maxAttemptsCount)
    {
        Console.WriteLine("You've lost! Better luck next time!");
        Console.WriteLine($"Secret number is: {secretNumber}");
        break;
    }
    Console.Write("Enter your guess: ");
    string? rawGuess = Console.ReadLine();
    bool isNumberValid = int.TryParse(rawGuess, out int guess);
    if (isNumberValid && guess >= 1 && guess <= 100)
    {
        if (guess > secretNumber)
        {
            Console.WriteLine("Too high!");
            Console.WriteLine($"You have {maxAttemptsCount - attemptsCount} attempts!");
            attemptsCount++;
        }
        else if (guess < secretNumber)
        {
            Console.WriteLine("Too low!");
            Console.WriteLine($"You have {maxAttemptsCount - attemptsCount} attempts!");
            attemptsCount++;
        }
        else
        {
            Console.WriteLine("You nailed it!");
            break;
        }
    }
    else
    {
        Console.WriteLine("Error: incorrect input.");
        Console.WriteLine("Please enter a number between 1 and 100");
        // Wrong input does not use limit
    }
}
