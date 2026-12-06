using System.Diagnostics;

Console.WriteLine("Day 1");

static int GetMostCommon(IEnumerable<int> values) => values
    .GroupBy(x => x)
    .OrderByDescending(x => x.Count())
    .Take(3)
    .Select(x => x.Key)
    .Aggregate((a,b) => a*b);

static int GetLeastCommon(IEnumerable<int> values) => values
    .GroupBy(x => x)
    .OrderBy(x => x.Count())
    .Take(3)
    .Select(x => x.Key)
    .Aggregate((a, b) => a * b);

int[] input = [.. File.ReadAllLines("input.txt").Select(x => int.Parse(x))];

Console.WriteLine("Part 1");
Stopwatch watch = Stopwatch.StartNew();
int result = GetMostCommon(input);
TimeSpan duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");

Console.WriteLine("Part 2");
watch.Restart();
result = GetLeastCommon(input);
duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");