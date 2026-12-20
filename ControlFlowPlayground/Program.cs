static string GetAgeCategory(int age) => age switch
{
    < 14 => "Child",
    < 18 => "Teenager",
    _ => "Adult"
};

static int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        string? rawNumber = Console.ReadLine();
        bool isNumberValid = int.TryParse(rawNumber, out int number);
        if (!isNumberValid
            || number < min
            || number > max)
        {
            Console.WriteLine($"Incorrect input. Enter digit between {min} and {max}");
            continue;
        }

        return number;
    }
    
}

static void FizzBuzz(int number)
{
    for (int i = 1; i <= number; i++)
    {
        if (i % 15 == 0)
        {
            Console.WriteLine("FizzBuzz");
        }
        else if (i % 5 == 0)
        {
            Console.WriteLine("Buzz");
        } 
        else if (i % 3 == 0)
        {
            Console.WriteLine("Fizz");
        }
        else
        {
            Console.WriteLine(i);
        }
    }
}

int age = ReadInt("Enter your age: ", 0, 120);
Console.WriteLine(GetAgeCategory(age));
int number = ReadInt("Enter a number for FizzBuzz: ", 1, 100);
FizzBuzz(number);



Console.WriteLine(Helpers.Max(3, 7));
Console.WriteLine(Helpers.Max(1, 5, 3));
Console.WriteLine(Helpers.Max(2.5, 1));

static class Helpers
{
    public static int Max(int a, int b)
    {
        return a > b ? a : b;
    }

    public static int Max(int a, int b, int c)
    {
        int maxAB = Max(a, b);
        return maxAB > c ? maxAB : c;
    }

    public static double Max(double a, double b)
    {
        return a > b ? a : b;
    }
}