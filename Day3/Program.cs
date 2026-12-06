using System.Diagnostics;

Console.WriteLine("Day 3");

static int CountSquares(string s)
{
    Forest forest = new(s);
    int total = 0;
    for (int y = 0; y < forest.Height - 1; y++)
    {
        for (int x = 0; x < forest.Width - 1; x++)
        {
            if (!forest[x, y]) continue;
            int delta = Math.Min(forest.Width - x, forest.Height - y);
            for (int i = 1; i < delta; i++)
            {
                if (forest[x + i, y] && forest[x, y + i] && forest[x + i, y + i])
                    total++;
            }
        }
    }
    return total;
}

static int CountRotatedSquares(string s)
{
    Forest forest = new(s);
    int total = 0;
    List<Square> list = [];
    for (int y = 0; y < forest.Height - 1; y++)
    {
        for (int x = 0; x < forest.Width - 1; x++)
        {
            if (!forest[x, y]) continue; // First corner
            for (int dy = 0; dy < forest.Height - y; dy++)
            {
                for (int dx = 0; dx < forest.Width - x; dx++)
                {

                    if (dx == 0 && dy == 0 ||
                        !forest[x + dx, y + dy] ||
                        !forest[x + dx - dy, y + dy + dx] ||
                        !forest[x - dy, y + dx]) continue;
                    Square square = new Square(new Point(x, y),
                        new Point(x + dx, y + dy),
                        new Point(x + dx - dy, y + dy + dx),
                        new Point(x - dy, y + dx));
                    if (list.Any(x => x.Equals(square))) continue;
                    list.Add(square);
                    total++;
                }
            }
        }
    }
    return total;
}

string data = File.ReadAllText("input.txt").TrimEnd();


Console.WriteLine("Part 1");
Stopwatch watch = Stopwatch.StartNew();
int result = CountSquares(data);
TimeSpan duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");

Console.WriteLine("Part 2");
watch.Restart();
result = CountRotatedSquares(data);
duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");


record Point(int X, int Y);
class Square(Point p1, Point p2, Point p3, Point p4)
{
    public Point P1 { get; } = p1;
    public Point P2 { get; } = p2;
    public Point P3 { get; } = p3;
    public Point P4 { get; } = p4;

    public bool Equals(Square? other)
    {
        if (other is null) return false;
        List<Point> p = [P1, P2, P3, P4];
        return p.Contains(other.P1) && p.Contains(other.P2) && p.Contains(other.P3) && p.Contains(other.P4);
    }

    public void Print(int w, int h)
    {
        Forest f = new(w, h);
        f[P1] = true;
        f[P2] = true;
        f[P3] = true;
        f[P4] = true;
        f.Print();
    }
}

class Forest
{
    private readonly bool[][] _data;
    public Forest(int width, int height)
    {
        Width = width;
        Height = height;
        _data = new bool[Height][];
        for (int y = 0; y < Height; y++)
        {
            _data[y] = new bool[width];
        }
    }

    public Forest(string data)
    {
        _data = [.. data.Split(["\n", "\r\n"], StringSplitOptions.RemoveEmptyEntries).Select(x => x.Select(y => y == '#').ToArray())];
        Height = _data.Length;
        Width = _data[0].Length;
        if (_data.Any(x => x.Length != Width)) throw new Exception();
    }
    public int Width { get; }
    public int Height { get; }
    public bool IsInBounds(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

    public bool this[int x, int y]
    {
        set => _data[y][x] = value; get => IsInBounds(x, y) && _data[y][x];
    }

    public bool this[Point point]
    {
        set => this[point.X, point.Y] = value;
        get => this[point.X, point.Y];
    }

    public void Print()
    {
        for (int y = 0; y < Width; y++)
        {
            for (int x = 0; x < Height; x++)
            {
                Console.Write(this[x, y] ? '#' : '.');
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }
}