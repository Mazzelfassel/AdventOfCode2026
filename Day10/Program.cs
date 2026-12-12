using Day10;
using System.Diagnostics;

Console.WriteLine("Day10");

static long Analyze(string data) => data
    .Split("\n\n")
    .Select(x => SubAnalyze(x.Split("\n")))
    .Aggregate((a, b) => a * b);

static long SubAnalyze(string[] data)
{
    Grid grid = new(data);
    Node[] nodes = [.. grid.Coordinates().Where(x => grid[x] == '@').Select(x => FindPath(x, grid))];
    //grid.Print(nodes);
    return nodes.Sum(x => x.Depth);
}


static Node FindPath(Coordinate start, Grid grid)
{
    Node current = new(start, null, 0);
    Queue<Node> queue = new([current]);
    HashSet<Coordinate> visited = [];
    while (queue.TryDequeue(out Node? node))
    {
        if (!visited.Add(node.Position)) continue;
        switch (grid[node.Position])
        {
            case 'S':
                return node;
            case '.':
            case '@':
                foreach (Coordinate c in grid.GetAdjacent(node.Position))
                {
                    queue.Enqueue(new Node(c, node, node.Depth + 1));
                }
                break;
            default:
                break;
        }
    }
    throw new Exception("No path found");
}

string data = File.ReadAllText("input.txt").Trim();


/*
 data = ("###################\n#@#...#@....#@....#\n#.#.#.#.###.#.#####\n#...#.#.#.#.#.#...#\n#.#####.#.#.#.#.#.#\n#....S#...#S#...#S#\n" +
    "###################\n\n#########################\n" +
    "#@..#.#@....#@..#.#@....#\n#.###.#.#####.#.#.#####.#\n#.....#.#...#.#.#.#.#...#\n#####.#.#.###.###.#.#.###\n#....S#....S#....S#....S#\n" +
    "#########################\n\n#########################\n#@..#...#@....#.#@......#\n" +
    "#.#.#.#.#.#####.#.#.#####\n#.#...#.#.#.....#.#.....#\n#.#######.#.###.#.#####.#\n" +
    "#...#...#.#...#.#.#...#.#\n#.#.#.###.###.#.#.###.#.#\n#.#....S#.....#S#...#..S#\n#########################");
//*/


Console.WriteLine("Part 1");
Stopwatch watch = Stopwatch.StartNew();
long result = Analyze(data);
TimeSpan duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");

/*Console.WriteLine("Part 2");
watch.Restart();
result = Generate(seed, start + 100000000000000, length);
duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");*/
