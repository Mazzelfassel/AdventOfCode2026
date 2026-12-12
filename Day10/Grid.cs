
namespace Day10;

public class Grid
{
    public Grid(string[] lines)
    {
        Width = lines[0].Length;
        Height = lines.Length;
        _data = new char[Width, Height];
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                _data[x, y] = lines[y][x];
            }
        }
    }
    public int Width { get; }
    public int Height { get; }
    private readonly char[,] _data;

    public char this[Coordinate c]
    {
        get => _data[c.X, c.Y];
        set => _data[c.X, c.Y] = value;
    }

    public IEnumerable<Coordinate> Coordinates()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                yield return new Coordinate(x, y);
            }
        }
    }

    public IEnumerable<Coordinate> GetAdjacent(Coordinate coordinate)
    {
        if (coordinate.X > 0) yield return coordinate + Coordinate.Left;
        if (coordinate.X < Width - 1) yield return coordinate + Coordinate.Right;
        if (coordinate.Y > 0) yield return coordinate + Coordinate.Down;
        if (coordinate.Y < Height - 1) yield return coordinate + Coordinate.Up;
    }

    public void Print()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                Console.Write(_data[x, y]);
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    public void Print(params IEnumerable<Node> path)
    {
        ConsoleColor[,] colors = new ConsoleColor[Width, Height];
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                colors[x, y] = ConsoleColor.White;
            }
        }
        foreach (Node node in path)
        {
            Node? current = node;
            while (current is not null)
            {
                colors[current.Position.X, current.Position.Y] = ConsoleColor.Red;
                current = current.Previous;
            }
        }
        ConsoleColor previousColor = Console.ForegroundColor;
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                Console.ForegroundColor = colors[x, y];
                Console.Write(_data[x, y]);
            }
            Console.WriteLine();
        }
        Console.WriteLine();
        Console.ForegroundColor = previousColor;
    }
}