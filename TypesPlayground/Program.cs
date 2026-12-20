double a = 0.1;
double b = 0.2;
decimal x = 0.1m;
decimal y = 0.2m;
Console.WriteLine($"double: {a + b}");
Console.WriteLine($"decimal: {x + y}");
// double is less precise than decimal

int p = 7;
int q = 2;
Console.WriteLine(p / q);
Console.WriteLine((double) p / q);
Console.WriteLine((double)(p / q));
// casting type after the operation results in loss of fraction

Console.Write("Enter your name: ");
string? name = Console.ReadLine();
Console.Write("Enter your age: ");
string? rawAge = Console.ReadLine();
// TryParse returns a bool
bool isAgeValid = int.TryParse(rawAge, out int age);
Console.WriteLine($"Hello, {name}! After 5 years you will be {age + 5} years old");
Console.WriteLine(isAgeValid);
Console.WriteLine(name.Length);
Console.WriteLine(name[0]);
name.ToUpper(); // strings are immutable
Console.WriteLine(name);
string upperName = name.ToUpper();
Console.WriteLine(name);
Console.WriteLine(upperName);