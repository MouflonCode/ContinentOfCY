namespace ContinentOfCY.Game;

public readonly struct EntityPair
{
    public EntityPair(int firstId, int secondId)
    {
        FirstId = firstId;
        SecondId = secondId;
    }

    public int FirstId { get; }
    public int SecondId { get; }
}
