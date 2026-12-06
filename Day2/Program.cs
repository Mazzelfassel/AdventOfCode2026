using System.Diagnostics;

Console.WriteLine("Day 2");

const string path = "roygbv";

static int GetDistance(string program)
{
    int current = 0;
    int distance = 0;
    foreach (int item in program.Select(x => path.IndexOf(x)))
    {
        int next = item;
        if (next <= current) next += path.Length;
        distance += next - current;
        current = item;
    }
    return distance;
}

static string Rearrange(string program) => string.Concat(program
    .GroupBy(x => x)
    .OrderByDescending(x => (path.IndexOf(x.Key) + path.Length - 1) % path.Length)
    .Select(x => new string(x.Key, x.Count())));

string data = File.ReadAllText("input.txt").TrimEnd();


Console.WriteLine("Part 1");
Stopwatch watch = Stopwatch.StartNew();
int result = GetDistance(data);
TimeSpan duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");

Console.WriteLine("Part 2");
watch.Restart();
result = GetDistance(Rearrange(data));
duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");