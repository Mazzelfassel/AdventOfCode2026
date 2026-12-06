using System.Diagnostics;

Console.WriteLine("Day 4");

static bool IsValid(string code, int segmentSize)
{
    if (segmentSize > code.Length) return false;
    int segmentCount = (int)Math.Ceiling((double)code.Length / segmentSize);
    for (int i = 0; i < segmentSize; i++)
    {
        char c = '?';
        for (int j = 0; j < segmentCount; j++)
        {
            int index = j * segmentSize + i;
            char s = index < code.Length ? code[index] : '?';
            if (c == '?') c = s;
            else if (s != c && s != '?') return false;
        }
    }
    return true;
}

static int Analyze(string code)
{
    if (code.Length == 0 || code.All(x => x == code[0])) return 1;
    for (int l = 1; l < code.Length; l++)
    {
        if (IsValid(code, l)) return l;
    }
    return code.Length;
}

string[] lines = File.ReadAllLines("input.txt");

Console.WriteLine("Part 1");
Stopwatch watch = Stopwatch.StartNew();
int total = lines.Sum(Analyze);
TimeSpan duration = watch.Elapsed;
Console.WriteLine($"Result: {total}");
Console.WriteLine($"Runtime: {duration}");

Console.WriteLine("Part 2");
watch.Restart();
total = Analyze(string.Concat(lines));
duration = watch.Elapsed;
Console.WriteLine($"Result: {total}");
Console.WriteLine($"Runtime: {duration}");