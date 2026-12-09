using System.Diagnostics;

Console.WriteLine("Day9");

Dictionary<char, int> PrintTimes = new()
{
    ['|'] = 2,
    ['-'] = 3,
    ['F'] = 5,
    ['7'] = 7,
    ['L'] = 11,
    ['J'] = 13
};

static long Analyze(string[] lines, Dictionary<char, int> printTimes)
{
    Grid grid = new(lines);
    //grid.Print();

    int changes;
    do
    {
        changes = 0;
        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                if (grid[x, y] == '.')
                {
                    (int x, int y)[] connections = [.. FindConnections(grid, x, y)];
                    if (connections.Length > 2)
                    {
                        connections = [.. connections.Where(p => grid[p.x, p.y] != '.')];
                        if (connections.Length > 2) throw new Exception("Invalid connections");
                    }
                    if (connections.Length < 2) continue;
                    grid[x, y] = (connections[0].x - x, connections[0].y - y, connections[1].x - x, connections[1].y - y) switch
                    {
                        (0, -1, 0, 1) or (0, 1, 0, -1) => '|',
                        (-1, 0, 1, 0) or (1, 0, -1, 0) => '-',
                        (-1, 0, 0, 1) or (0, 1, -1, 0) => '7',
                        (0, 1, 1, 0) or (1, 0, 0, 1) => 'F',
                        (-1, 0, 0, -1) or (0, -1, -1, 0) => 'J',
                        (1, 0, 0, -1) or (0, -1, 1, 0) => 'L',
                        _ => throw new Exception("Invalid"),
                    };
                    changes++;
                }
            }
        }
    }
    while (changes > 0);

    long total = 0;
    for (int y = 0; y < grid.Height; y++)
    {
        for (int x = 0; x < grid.Width; x++)
        {
            if (!printTimes.TryGetValue(grid[x, y], out int time)) continue;
            total += time * (1 + y + x * 1000);
        }
    }
    return total;
}

static IEnumerable<(int x, int y)> FindConnections(Grid grid, int x, int y)
{
    if (grid.TryGet(x - 1, y) is 'F' or '-' or 'L' or '.') // Left 
        yield return (x - 1, y);
    if (grid.TryGet(x + 1, y) is '7' or '-' or 'J' or '.') // Right 
        yield return (x + 1, y);
    if (grid.TryGet(x, y - 1) is 'F' or '|' or '7' or '.') // Top
        yield return (x, y - 1);
    if (grid.TryGet(x, y + 1) is 'L' or '|' or 'J' or '.') // Bottom
        yield return (x, y + 1);
}


string[] data = File.ReadAllLines("input.txt");

//data = ["...#..", "......", "F...F.", "L..7..", "......", "...#.."];
//data = ["..........", ".|.F..|...", "..|....-..", "...L.F-..J", "L...#...-.", ".....-...|", "..7#L..|..", "|.........", "..||..-.-.", ".........."];
//data = ["F-7", "|#|", "L-J"];

Console.WriteLine("Part 1");
Stopwatch watch = Stopwatch.StartNew();
long result = Analyze(data, PrintTimes);
TimeSpan duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");

class Grid
{
    public Grid(string[] lines)
    {
        Width = lines.Length;
        Height = lines[0].Length;
        _data = new char[Height, Width];
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                this[x, y] = lines[y][x];
            }
        }
    }
    public int Width { get; }
    public int Height { get; }
    private readonly char[,] _data;

    public char this[int x, int y]
    {
        get => _data[x, y];
        set => _data[x, y] = value;
    }

    public char TryGet(int x, int y) => x < 0 || y < 0 || x >= Width || y >= Height ? '?' : this[x, y];

    public void Print()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                Console.Write(this[x, y]);
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }
}