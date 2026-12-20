namespace ContinentOfCY.Game;

internal readonly struct NearbyRadius
{
    private readonly float _radius;
    private readonly bool _leaveOfBody;

    private NearbyRadius(float radius, bool leaveOfBody)
    {
        _radius = radius;
        _leaveOfBody = leaveOfBody;
    }

    public static NearbyRadius LeaveOfBody()
    {
        return new NearbyRadius(0f, true);
    }

    public static NearbyRadius Fixed(float radius)
    {
        return new NearbyRadius(radius, false);
    }

    public float Of(WorldEntity entity)
    {
        return _leaveOfBody ? Interest.LeaveOf(entity) : _radius;
    }
}
