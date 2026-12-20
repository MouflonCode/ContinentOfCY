namespace ContinentOfCY.Game;

public readonly struct HashShift
{
    public HashShift(int id, HashShiftKind kind)
    {
        Id = id;
        Kind = kind;
    }

    public int Id { get; }
    public HashShiftKind Kind { get; }

    public bool Quiet => Kind == HashShiftKind.None;

    public static HashShift Idle(int id)
    {
        return new HashShift(id, HashShiftKind.None);
    }
}
