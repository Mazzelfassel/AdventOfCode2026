using Day6;
using System.Diagnostics;

Console.WriteLine("Day 6");

static Dictionary<int, Node> GenerateNodes(string[] data)
{
    Dictionary<int, Node> nodes = [];
    foreach (string entry in data)
    {
        string[] parts = entry.Split('-');
        int from = int.Parse(parts[0]);
        if (!nodes.TryGetValue(from, out Node? n))
        {
            n = new Node(from);
            nodes.Add(from, n);
        }
        foreach (int to in parts[1].Split(',').Select(int.Parse))
        {
            Node? neighbour = n.Neighbours.FirstOrDefault(x => x.Id == to);
            if (neighbour is not null) continue;
            if (!nodes.TryGetValue(to, out neighbour))
            {
                neighbour = new Node(to);
                nodes.Add(to, neighbour);
            }
            neighbour.Neighbours.Add(n);
            n.Neighbours.Add(neighbour);
        }
    }
    return nodes;
}

static int Analyze(string[] data)
{
    Dictionary<int, Node> nodes = GenerateNodes(data);
    HashSet<int> visited = [];
    Dictionary<int, Node> current = nodes.Where(x => x.Value.Neighbours.Count < 4).ToDictionary();
    while (current.Count > 1)
    {
        foreach (Node value in current.Values) visited.Add(value.Id);
        current = current
            .SelectMany(x => x.Value.Neighbours
            .Where(y => !visited.Contains(y.Id))
            .Select(y => new KeyValuePair<int, Node>(y.Id, y)))
            .Distinct()
            .ToDictionary();
    }
    return current.Keys.First();
}

static Node CompleteEdge(Node target)
{
    if (target.Coordinate is null) throw new Exception("Target has no coordinate");
    Node known = target.Neighbours.First(x => x.IsEdge && x.Coordinate is not null);
    int deltaX = target.Coordinate.X - known.Coordinate!.X;
    int deltaY = target.Coordinate.Y - known.Coordinate!.Y;
    if (target.IsCorner) (deltaX, deltaY) = (deltaY, -deltaX);

    Node unknown = target.Neighbours.First(x => x.IsEdge && x.Coordinate is null);
    unknown.Coordinate = new Coordinate(target.Coordinate.X + deltaX, target.Coordinate.Y + deltaY);
    return unknown;
}
static Node CompleteInner(Node target, HashSet<Coordinate> knownPoints)
{
    Coordinate[] referencePoints = target.Neighbours.Where(x => x.Coordinate is not null).Select(x => x.Coordinate!).Take(2).ToArray();
    int xDIff = referencePoints[0].X - referencePoints[1].X;
    int yDIff = referencePoints[0].Y - referencePoints[1].Y;
    Coordinate coord;
    if (xDIff > 1 || xDIff < -1 || yDIff > 1 || yDIff < -1)
    {
        if (yDIff is < -1 or > 1)
        {
            coord = new Coordinate(referencePoints[0].X, referencePoints[0].Y - yDIff / 2);
        }
        else if (xDIff is < -1 or > 1)
        {
            coord = new Coordinate(referencePoints[0].X - xDIff / 2, referencePoints[0].Y);
        }
        else throw new Exception();
    }
    else
    {
        coord = new(referencePoints[0].X - xDIff, referencePoints[0].Y);
        if (knownPoints.Contains(coord))
        {
            coord = new(referencePoints[0].X, referencePoints[0].Y - yDIff);
            if (knownPoints.Contains(coord)) throw new Exception();
        }
    }
    if (knownPoints.Contains(coord)) throw new Exception();

    target.Coordinate = coord;
    return target;

}
static void BuildGrid(IEnumerable<Node> nodes, int offset)
{
    HashSet<Node> remainingNodes = [.. nodes];
    HashSet<Coordinate> processedNodes = [];
    foreach (Node node in remainingNodes) node.Coordinate = null;

    Node[] corners = [.. remainingNodes.Where(x => x.Neighbours.Count == 2)];

    // Edges
    Node current = corners[offset];
    current.Coordinate = new Coordinate(0, 0);
    Process(current);
    current = corners[offset].Neighbours[0];
    current.Coordinate = new Coordinate(0, 1);
    Process(current);
    while (current.Neighbours.Where(x => x.IsEdge).Any(x => x.Coordinate is null))
    {
        current = CompleteEdge(current);
        Process(current);
    }

    // Fill
    while (remainingNodes.Count > 0)
    {
        Node[] targets = [.. remainingNodes.Where(x => x.Neighbours.Count(y => y.Coordinate is not null) >= 2)];
        foreach (Node target in targets)
        {
            CompleteInner(target, processedNodes);
            Process(target);
        }

    }

    void Process(Node n)
    {
        remainingNodes.Remove(n);
        if (!processedNodes.Add(n.Coordinate!)) throw new Exception("Already processed");
    }
}

static void MirrorGrid(IEnumerable<Node> nodes, bool horizontal)
{
    if (!horizontal)
    {
        int w = nodes.Max(x => x.Coordinate?.X ?? 0);
        foreach (Node node in nodes)
        {
            if (node.Coordinate is null) continue;
            node.Coordinate = new Coordinate(w - node.Coordinate.X, node.Coordinate.Y);
        }
    }
    else
    {
        int h = nodes.Max(x => x.Coordinate?.Y ?? 0);
        foreach (Node node in nodes)
        {
            if (node.Coordinate is null) continue;
            node.Coordinate = new Coordinate(node.Coordinate.X, h - node.Coordinate.Y);
        }
    }
}

static Coordinate? CreateCoordinates(string[] data, int targetId, Dictionary<int, Coordinate> knownCoordinates)
{
    Dictionary<int, Node> nodes = GenerateNodes(data);
    for (int i = 0; i < 4; i++)
    {
        BuildGrid(nodes.Values, i);
        if (Verify(nodes, knownCoordinates)) break;
        MirrorGrid(nodes.Values, false);
        if (Verify(nodes, knownCoordinates)) break;
        MirrorGrid(nodes.Values, true);
        if (Verify(nodes, knownCoordinates)) break;
        MirrorGrid(nodes.Values, true);
        MirrorGrid(nodes.Values, false);
        if (Verify(nodes, knownCoordinates)) break;
        if (i == 3) throw new Exception("Not found");
    }
    Coordinate offset = knownCoordinates.First().Value - nodes[knownCoordinates.First().Key].Coordinate!;
    return nodes[targetId].Coordinate! + offset;
}

static bool Verify(Dictionary<int, Node> nodes, Dictionary<int, Coordinate> knownCoordinates)
{
    (Coordinate, Coordinate)? last = null;
    int matches = 0;
    foreach ((int id, Coordinate knownCoordinate) in knownCoordinates)
    {
        if (last != null)
        {
            Coordinate? coord = nodes[id].Coordinate;
            if (coord is null) continue;
            Coordinate d1 = coord - last.Value.Item2;
            Coordinate d2 = knownCoordinate - last.Value.Item1;
            if (d1 == d2) matches++;
        }
        last = (knownCoordinate, nodes[id].Coordinate!);
    }
    return matches == knownCoordinates.Count - 1;
}


string[] data = File.ReadAllLines("input.txt");


Console.WriteLine("Part 1");
Stopwatch watch = Stopwatch.StartNew();
int result = Analyze(data);
TimeSpan duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");

Console.WriteLine("Part 2");
watch.Restart();
Coordinate? result2 = CreateCoordinates(data, 2026, new Dictionary<int, Coordinate>()
{
    [1] = new Coordinate(47, 30),
    [2] = new Coordinate(29, 59),
    [3] = new Coordinate(56, 35),
});
duration = watch.Elapsed;
Console.WriteLine($"Result: {result2}");
Console.WriteLine($"Runtime: {duration}");
