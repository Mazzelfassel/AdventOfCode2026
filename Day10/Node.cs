namespace Day10;


public class Node(Coordinate position, Node? previous, int depth)
{
    public Coordinate Position { get; } = position;

    public Node? Previous { get; } = previous;
    public int Depth => depth;
}
