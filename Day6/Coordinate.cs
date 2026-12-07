namespace Day6;

public record class Coordinate(int X, int Y)
{
    public override string ToString() => $"( {X,3} | {Y,3} )";
    public static Coordinate operator -(Coordinate c) => new(-c.X, -c.Y);
    public static Coordinate operator -(Coordinate left, Coordinate right) => new(left.X - right.X, left.Y - right.Y);
    public static Coordinate operator +(Coordinate left, Coordinate right) => new(left.X + right.X, left.Y + right.Y);
}