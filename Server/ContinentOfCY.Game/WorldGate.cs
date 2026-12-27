namespace ContinentOfCY.Game;

public sealed class WorldGate
{
    public WorldGate(GameBroadcaster broadcaster, AoiService aoi, JoinReply joinReply, ChatService chat)
    {
        Broadcaster = broadcaster;
        Aoi = aoi;
        JoinReply = joinReply;
        Chat = chat;
    }

    public GameBroadcaster Broadcaster { get; }
    public AoiService Aoi { get; }
    public JoinReply JoinReply { get; }
    public ChatService Chat { get; }
}
