int secretNumber = Random.Shared.Next(1, 101);
Console.WriteLine(secretNumber);  // temporarily displaying for testing purposes
Console.Write("Enter your guess: ");
string? rawGuess = Console.ReadLine();
bool isNumberValid = int.TryParse(rawGuess, out int guess);
if (isNumberValid)
{
    if (guess > secretNumber)
    {
        Console.WriteLine("Too high!");
    }
    else if (guess < secretNumber)
    {
        Console.WriteLine("Too low!");
    }
    else
    {
        Console.WriteLine("You nailed it!");
    }
}
else
{
    Console.WriteLine("Error: incorrect input.");
    Console.WriteLine("Please enter a number between 1 and 100");
}