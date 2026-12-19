namespace ContinentOfCY.Game;

public sealed class WorldGate
{
    public WorldGate(GameBroadcaster broadcaster, AoiService aoi, JoinReply joinReply)
    {
        Broadcaster = broadcaster;
        Aoi = aoi;
        JoinReply = joinReply;
    }

    public GameBroadcaster Broadcaster { get; }
    public AoiService Aoi { get; }
    public JoinReply JoinReply { get; }
}
