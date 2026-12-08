using System.Diagnostics;

Console.WriteLine("Day 7");

static Dictionary<string, CaseBase> GenerateCases(string[] lines)
{
    Dictionary<string, CaseBase> caseLookup = [];

    foreach (string line in lines)
    {
        string[] parts = [.. line.Split("is")];
        string id = parts[0].Trim();
        parts[1] = parts[1].Trim();
        if (parts[1].StartsWith("at"))
        {
            string[] coords = parts[1][3..].Split(',');
            caseLookup.Remove(id);
            caseLookup.Add(id, new CoordinateCase(id, int.Parse(coords[0].Trim()), int.Parse(coords[1].Trim())));
        }
        else if (parts[1].StartsWith("between"))
        {
            string[] ids = parts[1][8..].Split("and");
            if (caseLookup.TryGetValue(id, out CaseBase? cb))
            {
                if (cb is CoordinateCase) continue;
                caseLookup.Remove(id);
            }
            caseLookup.Add(id, new BetweenCase(id, ids[0].Trim(), ids[1].Trim()));
        }
        else
        {
            string[] p = parts[1].Split("from");
            string[] coords = p[0].Split(',');
            if (caseLookup.TryGetValue(id, out CaseBase? cb))
            {
                if (cb is CoordinateCase) continue;
                caseLookup.Remove(id);
            }
            caseLookup.Add(id, new DistanceCase(id, p[1].Trim(), int.Parse(coords[0].Trim()), int.Parse(coords[1].Trim())));
        }
    }
    return caseLookup;
}

static List<CaseBase> GenerateCases2(string[] lines)
{
    List<CaseBase> caseLookup = [];

    foreach (string line in lines)
    {
        string[] parts = [.. line.Split("is")];
        string id = parts[0].Trim();
        parts[1] = parts[1].Trim();
        if (parts[1].StartsWith("at"))
        {
            string[] coords = parts[1][3..].Split(',');
            caseLookup.Add(new CoordinateCase(id, int.Parse(coords[0].Trim()), int.Parse(coords[1].Trim())));
        }
        else if (parts[1].StartsWith("between"))
        {
            string[] ids = parts[1][8..].Split("and");
            caseLookup.Add(new BetweenCase(id, ids[0].Trim(), ids[1].Trim()));
        }
        else
        {
            string[] p = parts[1].Split("from");
            string[] coords = p[0].Split(',');
            caseLookup.Add(new DistanceCase(id, p[1].Trim(), int.Parse(coords[0].Trim()), int.Parse(coords[1].Trim())));
        }
    }
    return caseLookup;
}


static (int X, int Y) Analyze(string[] lines, string target)
{

    Dictionary<string, CaseBase> caseLookup = GenerateCases(lines);
    if (!caseLookup.ContainsKey(target)) throw new Exception();
    int i = 10000;
    while (true)
    {
        foreach ((string id, CaseBase c) in caseLookup)
        {
            if (c.Id == target && c is CoordinateCase scc) return (scc.X, scc.Y);
            switch (c)
            {
                case DistanceCase dc:
                    if (!caseLookup.TryGetValue(dc.ReferenceId, out CaseBase? cb))
                    {
                        caseLookup.Remove(dc.Id);
                        break;
                    }
                    if (cb is not CoordinateCase cc) break;
                    caseLookup[dc.Id] = new CoordinateCase(dc.Id, dc.DeltaX + cc.X, dc.DeltaY + cc.Y);
                    break;
                case BetweenCase bc:
                    if (!caseLookup.TryGetValue(bc.To, out CaseBase? toCb) || !caseLookup.TryGetValue(bc.From, out CaseBase? fromCb))
                    {
                        caseLookup.Remove(bc.Id);
                        break;
                    }
                    if (fromCb is not CoordinateCase fromCC || toCb is not CoordinateCase toCC) break;
                    caseLookup[bc.Id] = new CoordinateCase(bc.Id, (toCC.X + fromCC.X) / 2, (toCC.Y + fromCC.Y) / 2);
                    break;
                case CoordinateCase:
                default:
                    break;
            }
        }
        if (i-- <= 0) break;
    }
    return (0, 0);
}

static (int X, int Y) Analyze2(string[] lines, string target)
{
    List<CaseBase> cases = GenerateCases2(lines);
    foreach (CaseBase c in cases.ToArray())
    {
        switch (c)
        {
            case BetweenCase bc:
                if (!cases.Any(x => x.Id == bc.From))
                {
                    cases.Add(new BetweenCase(bc.From, bc.Id, bc.To, -2));
                }
                if (!cases.Any(x => x.Id == bc.To))
                {
                    cases.Add(new BetweenCase(bc.To, bc.From, bc.Id, 2));
                }
                break;
            case DistanceCase dc:
                cases.Add(new DistanceCase(dc.ReferenceId, dc.Id, -dc.DeltaX, -dc.DeltaY));
                break;
            case CoordinateCase:
            default:
                break;
        }
    }

    CaseBase targetCase = cases.Find(x => x.Id == target) ?? throw new Exception();
    HashSet<CaseBase> found = [];
    Stack<CaseBase> stack = new([targetCase]);
    while (stack.Count > 0)
    {
        CaseBase c = stack.Pop();
        if (!found.Add(c)) continue;

        switch (c)
        {
            case DistanceCase dc:
                foreach (CaseBase? item in cases.Where(x => x.Id == dc.ReferenceId)) stack.Push(item);
                break;
            case BetweenCase bc:
                foreach (CaseBase? item in cases.Where(x => x.Id == bc.From)) stack.Push(item);
                foreach (CaseBase? item in cases.Where(x => x.Id == bc.To)) stack.Push(item);
                break;
            case CoordinateCase:
            default:
                break;
        }
    }

    //var x = found.Select(x => x.Id).Distinct().ToArray();
    for (int n = 0; n < 10; n++)
    {
        var b = found.OfType<DistanceCase>().ToArray();
        DistanceCase? dc = b.FirstOrDefault(x => !found.Any(y => y is not DistanceCase && y.Id == x.ReferenceId));
        if (dc is not null) 
        {
            found.Add(new CoordinateCase(dc.ReferenceId, 0, 0));
            Console.WriteLine(dc.ReferenceId);
        }
    }

    //if (!cases.Any(x => x.Id == target)) throw new Exception();
    int i = 1000;
    cases = found.ToList();
    while (true)
    {
        for (int n = 0; n < cases.Count; n++)
        {
            CaseBase c = cases[n];
            if (c.Id == target && c is CoordinateCase scc) return (scc.X, scc.Y);
            switch (c)
            {
                case DistanceCase dc:
                    {
                        if (cases.Find(x => x.Id == dc.ReferenceId) is CoordinateCase cc)
                        {
                            cases[n] = new CoordinateCase(dc.Id, dc.DeltaX + cc.X, dc.DeltaY + cc.Y);
                        }
                    }
                    break;
                case BetweenCase bc:
                    {
                        if (cases.Find(x => x.Id == bc.To) is CoordinateCase toCC && cases.Find(x => x.Id == bc.From) is CoordinateCase fromCC)
                        {
                            cases[n] = new CoordinateCase(bc.Id, (int)((toCC.X + fromCC.X) * bc.Factor), (int)((toCC.Y + fromCC.Y) * bc.Factor));
                        }
                    }
                    break;
                case CoordinateCase cc:
                    cases.RemoveAll(x => x != cc && x.Id == cc.Id);
                    break;
                default:
                    break;
            }
        }
        if (i-- <= 0) break;
    }
    return (0, 0);
}

string[] data = File.ReadAllLines("input.txt");

Console.WriteLine("Part 1");
Stopwatch watch = Stopwatch.StartNew();
(int, int) result = Analyze(data, "SHOVEL");
TimeSpan duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");

Console.WriteLine("Part 2");
watch.Restart();
result = Analyze2(data, "X");
duration = watch.Elapsed;
Console.WriteLine($"Result: {result}");
Console.WriteLine($"Runtime: {duration}");

abstract class CaseBase(string id)
{
    public string Id { get; } = id;
    public override string ToString() => Id;
};

class CoordinateCase(string id, int x, int y) : CaseBase(id)
{
    public int X { get; } = x;
    public int Y { get; } = y;

    public override string ToString() => $"{base.ToString()} = {X},{Y}";
}

class BetweenCase(string id, string from, string to, double factor = 0.5) : CaseBase(id)
{
    public string From { get; } = from;
    public string To { get; } = to;
    public double Factor { get; } = factor;
    public override string ToString() => $"{base.ToString()}: {From} <=> {To} ({Factor})" ;
}

class DistanceCase(string id, string referenceId, int deltaX, int deltaY) : CaseBase(id)
{
    public string ReferenceId { get; } = referenceId;
    public int DeltaX { get; } = deltaX;
    public int DeltaY { get; } = deltaY;

    public override string ToString() => $"{base.ToString()} => {ReferenceId}({DeltaY},{DeltaY})";
}