namespace Day6;

public class Node(int id)
{
    public int Id { get; } = id;
    public List<Node> Neighbours { get; } = [];
    public Coordinate? Coordinate { get; set; }

    public override bool Equals(object? obj) => obj is Node node && Id == node.Id;
    public override int GetHashCode() => HashCode.Combine(Id);

    public bool IsCorner => Neighbours.Count == 2;
    public bool IsEdge => Neighbours.Count <= 3;


    public Node? Left => Coordinate is not null ? Neighbours.FirstOrDefault(x => x.Coordinate is not null && x.Coordinate.X < Coordinate.X) : null;
    public Node? Right => Coordinate is not null ? Neighbours.FirstOrDefault(x => x.Coordinate is not null && x.Coordinate.X > Coordinate.X) : null;
    public Node? Up => Coordinate is not null ? Neighbours.FirstOrDefault(x => x.Coordinate is not null && x.Coordinate.Y < Coordinate.Y) : null;
    public Node? Down => Coordinate is not null ? Neighbours.FirstOrDefault(x => x.Coordinate is not null && x.Coordinate.Y > Coordinate.Y) : null;

    public override string ToString()
    {
        string s = Id.ToString();
        if (IsCorner) s += " C";
        else if (IsEdge) s += " E";
        if(Coordinate is not null) s += " " + Coordinate.ToString(); 
        return s;
    }
}
