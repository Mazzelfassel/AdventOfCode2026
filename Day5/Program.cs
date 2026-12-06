using System.Diagnostics;

Console.WriteLine("Day 5");

static int Calculate(string instructions)
{
    string[] parts = [.. instructions.Split(' ').Select(x => x[1..^1])];
    Console.WriteLine(string.Join(", ", parts));
    Func<string, string>[] commands = [.. parts.Select(Parse)];
    string[] currentStep = ["0"];
    string[] nextStep = [];
    HashSet<int> values = [];
    for (int i = 0; i < 3; i++)
    {
        nextStep = [.. currentStep.SelectMany(x => commands.Select(y => y(x)))];
        currentStep = nextStep;
        foreach (string item in nextStep)
        {
            values.Add(int.Parse(item));
        }
    }
    return values.Sum();
}

static int CalculateAll(string instructions)
{
    string[] parts = [.. instructions.Split(' ').Select(x => x[1..^1])];
    Console.WriteLine(string.Join(", ", parts));
    Func<string, string>[] commands = [.. parts.Select(Parse)];
    string[] currentStep = ["0"];
    string[] nextStep = [];
    HashSet<int> values = [];
    while(currentStep.Length > 0)
    {
        nextStep = [.. currentStep.SelectMany(x => commands.Select(y => y(x))).Where(x => x.Length <= 4 && !values.Contains(int.Parse(x)))];
        currentStep = nextStep;
        foreach (string item in nextStep)
        {
            values.Add(int.Parse(item));
        }
    }
    return values.Sum();
}

static Func<string, string> Parse(string code)
{
    if (code.StartsWith('*'))
    {
        int c = int.Parse(code[1..]);
        return v => (int.Parse(v) * c).ToString();
    }
    else if (code.StartsWith('/'))
    {
        int c = int.Parse(code[1..]);
        return v => (int.Parse(v) / c).ToString();
    }
    else if (code.Contains("->"))
    {
        int i = code.IndexOf("->");
        string from = code[..i];
        string to = code[(i + 2)..];
        return v => v.Replace(from, to);
    }
    else if (code == "oct")
    {
        return v => Convert.ToString(int.Parse(v), 8);
    }
    else if (code == "bksp")
    {
        return v => v.Length > 1 ? v[..^1] : "0";
    }
    else
    {
        int c = int.Parse(code);
        return v => (int.Parse(v) * 10 + c).ToString();
    }
}

string data = File.ReadAllText("input.txt").TrimEnd();

//data = "[9] [*9] [/2] [1->9] [oct] [bksp]";


Console.WriteLine("Part 1");
Stopwatch watch = Stopwatch.StartNew();
int result = Calculate(data);
TimeSpan duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");

Console.WriteLine("Part 2");
watch.Restart();
result = CalculateAll(data);
duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");