using System.Diagnostics;

Console.WriteLine("Day8");

static string Generate(string seed, long start, int length)
{
    long i = 1;
    List<long> iterations = [seed.Length];
    long end = start + length;
    while (iterations[^1] < end)
    {
        iterations.Add(iterations[^1] + i++);
    }

    string s = string.Empty;
    for (int l = 0; l < length; l++)
    {
        long pos = start + l -1;
        int n = iterations.Count-1;
        while (n >= 0)
        {
            if (pos >= iterations[n])
            {
                pos = n*2+1 - (pos - iterations[n])-1;
            }
            n--;
        }
        s += seed[(int)pos];
    }
    return s;
}

string[] data = File.ReadAllLines("input.txt");


//data = ["Seed: abcde", "Password start: 60", "Password length: 8"];

string seed = data[0][6..];
int start = int.Parse(data[1][16..]);
int length = int.Parse(data[2][17..]);

Console.WriteLine("Part 1");
Stopwatch watch = Stopwatch.StartNew();
string result = Generate(seed, start, length);
TimeSpan duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");

Console.WriteLine("Part 2");
watch.Restart();
result = Generate(seed, start + 100000000000000, length);
duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");