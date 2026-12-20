List<int> numbers = new List<int>();
numbers.Add(35);
numbers.Add(46);
numbers.Add(18);
numbers.Add(69);
numbers.Add(33);

int sum = 0;
foreach (var number in numbers)
{
    sum += number;
    Console.WriteLine(number);
}
Console.WriteLine(sum);