public class SF2 : Character
{
    public List<string?> Moves { get; set; } = [];

    public override string Display()
    {
        return $"Id: {Id}\nName: {Name}\nDescription: {Description}\nMoves: {string.Join(", ", Moves)}\n";
    }
}