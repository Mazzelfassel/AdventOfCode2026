using Day6;

namespace Day9;

public enum ENodeState
{
    Free,
    Fixed,
    SemiFixed
}

public class Node
{
    public char Key { get; }
    public Coordinate Position { get; }
    public Node? Previous { get; }
    public int Length { get; }
    public ENodeState Locked { get; }
    public List<Coordinate> LockedCoordinates { get; } = [];

    public Node(char key, Coordinate position, ENodeState locked, Node? previous)
    {
        if (key is '#' or '.') throw new Exception("Invalid key");
        Key = key;
        Position = position;
        Previous = previous;
        Locked = locked;
        Length = (previous?.Length ?? 0) + 1;
    }

    public void Apply(Grid grid)
    {
        if (Locked != ENodeState.Fixed) grid[Position] = Key;
    }

    public void Revert(Grid grid)
    {
        if (Locked != ENodeState.Fixed) grid[Position] = '.';
    }

    public Coordinate GetNext()
    {
        if (Previous is not null) return CalculateNext(Key, Position, Previous.Position);
        else
        {
            return Key switch
            {
                '|' => Position + Coordinate.Up,
                '-' => Position + Coordinate.Left,
                'F' => Position + Coordinate.Right,
                '7' => Position + Coordinate.Left,
                'L' => Position + Coordinate.Down,
                'J' => Position + Coordinate.Down,
                _ => throw new InvalidOperationException(),
            };
        }
    }

    public static Coordinate CalculateNext(char key, Coordinate position, Coordinate previous)
    {
        switch (key)
        {
            case '|':
                if (previous == position + Coordinate.Up) return position + Coordinate.Down;
                if (previous == position + Coordinate.Down) return position + Coordinate.Up;
                break;
            case '-':
                if (previous == position + Coordinate.Left) return position + Coordinate.Right;
                if (previous == position + Coordinate.Right) return position + Coordinate.Left;
                break;
            case 'F':
                if (previous == position + Coordinate.Right) return position + Coordinate.Up;
                if (previous == position + Coordinate.Up) return position + Coordinate.Right;
                break;
            case '7':
                if (previous == position + Coordinate.Left) return position + Coordinate.Up;
                if (previous == position + Coordinate.Up) return position + Coordinate.Left;
                break;
            case 'L':
                if (previous == position + Coordinate.Right) return position + Coordinate.Down;
                if (previous == position + Coordinate.Down) return position + Coordinate.Right;
                break;
            case 'J':
                if (previous == position + Coordinate.Left) return position + Coordinate.Down;
                if (previous == position + Coordinate.Down) return position + Coordinate.Left;
                break;
            default:
                throw new InvalidOperationException();
        }
        throw new InvalidOperationException();
    }
}
