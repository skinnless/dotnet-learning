int secretNumber = Random.Shared.Next(1, 101);
Console.WriteLine(secretNumber);  // temporarily displaying for testing purposes
int guessCount = 1;
while (true)
{
    if (guessCount > 7)
    {
        Console.WriteLine("You've lost! Better luck next time!");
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
            guessCount++;
        }
        else if (guess < secretNumber)
        {
            Console.WriteLine("Too low!");
            guessCount++;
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
    }
}
