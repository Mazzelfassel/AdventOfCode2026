using Day6;

namespace Day9;

public class Grid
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
    public char TryGet(Coordinate c) => c.X < 0 || c.Y < 0 || c.X >= Width || c.Y >= Height ? '?' : this[c];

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
        if (coordinate.X < Width-1) yield return coordinate + Coordinate.Right;
        if (coordinate.Y > 0) yield return coordinate + Coordinate.Down;
        if (coordinate.Y < Height-1) yield return coordinate + Coordinate.Up;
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
}