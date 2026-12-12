using Day6;
using Day9;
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

static Grid CreateAndCompleteGrid(string[] lines)
{
    Grid grid = new(lines);
    int changes;
    do
    {
        changes = 0;
        foreach (Coordinate pos in grid.Coordinates())
        {
            if (grid[pos] == '.')
            {
                char? connection = TryMakeConnection(grid, pos);
                if (connection is null) continue;
                grid[pos] = connection.Value;
                changes++;
            }
        }
    }
    while (changes > 0);
    return grid;
}

static char? TryMakeConnection(Grid grid, Coordinate pos)
{
    Coordinate[] connections = [.. FindConnections(grid, pos)];
    if (connections.Length > 2)
    {
        connections = [.. connections.Where(p => grid[p] != '.')];
        if (connections.Length > 2) throw new Exception("Invalid connections");
    }
    if (connections.Length < 2) return null;
    else return GetKey(pos, connections[0], connections[1]);
}

static long GetPrintTIme(Grid grid, Dictionary<char, int> printTimes)
{
    long total = 0;
    foreach (Coordinate pos in grid.Coordinates())
    {
        if (!printTimes.TryGetValue(grid[pos], out int time)) continue;
        total += time * (1 + pos.Y + pos.X * 1000);
    }
    return total;
}

static long Analyze(string[] lines, Dictionary<char, int> printTimes)
{
    Grid grid = CreateAndCompleteGrid(lines);
    return GetPrintTIme(grid, printTimes);
}

static IEnumerable<Coordinate> FindConnections(Grid grid, Coordinate c)
{
    if (grid.TryGet(c + Coordinate.Left) is 'F' or '-' or 'L' or '.')
        yield return c + Coordinate.Left;
    if (grid.TryGet(c + Coordinate.Right) is '7' or '-' or 'J' or '.')
        yield return c + Coordinate.Right;
    if (grid.TryGet(c + Coordinate.Down) is 'F' or '|' or '7' or '.')
        yield return c + Coordinate.Down;
    if (grid.TryGet(c + Coordinate.Up) is 'L' or '|' or 'J' or '.')
        yield return c + Coordinate.Up;
}

static Dictionary<Coordinate, Coordinate> FindSegments(Grid grid)
{
    Dictionary<Coordinate, Coordinate> segmentLookup = [];
    HashSet<Coordinate> checkedCoordinates = [];
    foreach (Coordinate pos in grid.Coordinates())
    {
        if (checkedCoordinates.Contains(pos)) continue;
        char key = grid[pos];
        Coordinate[] c = [.. GetConnected(key).Select(o => pos + o).Where(x => grid[x] == '.')];
        if (c.Length != 1) continue;
        checkedCoordinates.Add(pos);

        Coordinate previous = c[0];
        Coordinate current = pos;
        while (true)
        {
            c = [.. GetConnected(grid[current]).Select(o => current + o).Except([previous])];
            if (c.Length != 1) throw new Exception();
            if (grid[c[0]] == '.')
            {
                segmentLookup[pos] = current;
                segmentLookup[current] = pos;
                break;
            }
            else
            {
                previous = current;
                current = c[0];
            }
        }
    }
    return segmentLookup;
}

static IEnumerable<Coordinate> GetConnected(char key) => key switch
{
    '|' => [Coordinate.Down, Coordinate.Up],
    '-' => [Coordinate.Left, Coordinate.Right],
    'F' => [Coordinate.Up, Coordinate.Right],
    '7' => [Coordinate.Up, Coordinate.Left],
    'L' => [Coordinate.Down, Coordinate.Right],
    'J' => [Coordinate.Down, Coordinate.Left],
    _ => [],
};

static long Analyze2(string[] lines, Dictionary<char, int> printTimes)
{
    Console.ForegroundColor = ConsoleColor.White;
    Grid grid = CreateAndCompleteGrid(lines);
    grid.Print();
    Dictionary<Coordinate, Coordinate> segments = FindSegments(grid);

    //grid.Print();
    int y = Console.CursorTop;
    Coordinate start = grid.Coordinates().First(pos => grid[pos] is '|' or '-' or '7' or 'F' or 'J' or 'L');
    Node previous = new(grid[start], start, ENodeState.Fixed, null);
    int requiredLength = grid.Coordinates().Count(pos => grid[pos] is not '#');
    int steps = 0;
    int longest = 0;
    while (previous.Length < requiredLength - 1)
    {
        Coordinate current = previous.GetNext();
        if (current == start)
        {
            (Node n, int s) = Backtrack(previous, grid);
            steps -= s;
            previous = n;
        }
        else
        {

            char currentKey = grid[current];
            if (currentKey is '.')
            {
                if (TryMakeConnection(grid, current) is char connection)
                {
                    currentKey = connection;
                    previous = new(currentKey, current, ENodeState.SemiFixed, previous);
                }
                else
                {
                    Coordinate[] connections = [.. FindConnections(grid, current).Except([previous.Position]).Except(previous.LockedCoordinates)];
                    if (connections.Length > 0)
                    {
                        currentKey = GetKey(current, previous.Position, connections[0]);
                        previous = new(currentKey, current, connections.Length == 1 ? ENodeState.SemiFixed : ENodeState.Free, previous);
                    }
                    else
                    {
                        (Node n, int s) = Backtrack(previous, grid);
                        steps -= s;
                        previous = n;
                    }
                }
            }
            else previous = new(currentKey, current, ENodeState.Fixed, previous);
            previous.Apply(grid);
            steps++;
            if (previous.Length > longest)
            {
                longest = previous.Length;
                Console.WriteLine($"{longest}/{requiredLength}");
            }
        }
        //PrintPath(grid, previous);
    }
    //PrintPath(grid, previous);

    return GetPrintTIme(grid, printTimes);
}

static void PrintPath(Grid grid, Node path)
{
    int oldY = Console.CursorTop;
    grid.Print();
    Node? current = path;
    while (current != null)
    {
        Coordinate pos = current.Position;
        Console.CursorTop = oldY + (pos.Y);
        Console.CursorLeft = pos.X;
        if (current.Locked == ENodeState.Fixed) Console.ForegroundColor = ConsoleColor.Red;
        else if (current.Locked == ENodeState.Free) Console.ForegroundColor = ConsoleColor.Blue;
        else Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(current.Key);
        current = current.Previous;
    }
    Console.ForegroundColor = ConsoleColor.White;
    Console.SetCursorPosition(0, oldY);
    Thread.Sleep(20);
}

static (Node, int) Backtrack(Node node, Grid grid)
{
    Node current = node;
    Coordinate lastPos = current.Position;
    int backSteps = 0;
    while (current.Previous is not null)
    {
        current.Revert(grid);
        backSteps++;
        if (current.Locked == ENodeState.Free)
        {
            if (grid.GetAdjacent(current.Position)
                .Except(current.LockedCoordinates)
                .Any(pos => grid[pos] == '.'))
            {
                //PrintPath(grid, current.Previous);
                current.Previous.LockedCoordinates.Add(lastPos);
                return (current.Previous, backSteps);
            }
        }
        lastPos = current.Position;
        current = current.Previous;
        //PrintPath(grid, current);
    }
    return (current, backSteps);
}

static char GetKey(Coordinate pos, Coordinate a, Coordinate b) => (a.X - pos.X, a.Y - pos.Y, b.X - pos.X, b.Y - pos.Y) switch
{
    (0, -1, 0, 1) or (0, 1, 0, -1) => '|',
    (-1, 0, 1, 0) or (1, 0, -1, 0) => '-',
    (-1, 0, 0, 1) or (0, 1, -1, 0) => '7',
    (0, 1, 1, 0) or (1, 0, 0, 1) => 'F',
    (-1, 0, 0, -1) or (0, -1, -1, 0) => 'J',
    (1, 0, 0, -1) or (0, -1, 1, 0) => 'L',
    _ => throw new Exception("Invalid"),
};


string[] data = File.ReadAllLines("input.txt");

//data = ["...#..", "......", "F...F.", "L..7..", "......", "...#.."];
data = ["..........", ".|.F..|...", "..|....-..", "...L.F-..J", "L...#...-.", ".....-...|", "..7#L..|..", "|.........", "..||..-.-.", ".........."];
//data = ["F-7", "|#|", "L-J"];

Console.WriteLine("Part 1");
Stopwatch watch = Stopwatch.StartNew();
long result = Analyze(data, PrintTimes);
TimeSpan duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");

Console.WriteLine("Part 2");
watch.Restart();
result = Analyze2(data, PrintTimes);
duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");