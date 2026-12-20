List<int> numbers = new List<int>();
numbers.Add(35);
numbers.Add(46);
numbers.Add(18);
numbers.Add(69);
numbers.Add(33);

Console.WriteLine(SumOf(numbers));

static int SumOf(List<int> list)
{
    int sum = 0;
    foreach (var item in list)
    {
        sum += item;
    }

    return sum;
}

List<string> words = new List<string> { "apple", "pear", "apple", "plum", "pear", "apple" };
Dictionary<string, int> counts = new Dictionary<string, int>();

foreach (string word in words)
{
    if (counts.ContainsKey(word))
    {
        counts[word] += 1;
    }
    else
    {
        counts[word] = 1;
    }
}

Console.WriteLine(counts["apple"]);
if (counts.ContainsKey("kiwi")) 
{
    Console.WriteLine(counts["kiwi"]);
}
else
{
    Console.WriteLine("Kiwi not found");
}

static int IndexOfValue(List<int> list, int target)
{
    for (int i = 0; i < list.Count; i++)
    {
        if (list[i] == target)
        {
            return i;
        }
    }

    return -1;
}