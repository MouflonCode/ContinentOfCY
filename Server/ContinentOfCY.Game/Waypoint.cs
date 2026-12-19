namespace ContinentOfCY.Game;

public readonly struct Waypoint
{
    public Waypoint(float x, float z)
    {
        X = x;
        Z = z;
    }

    public float X { get; }
    public float Z { get; }
}
