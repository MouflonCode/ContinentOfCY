using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public readonly struct MovePulse
{
    public MovePulse(WorldEntity origin, PacketWriter payload, int tick, bool stop)
    {
        Origin = origin;
        Payload = payload;
        Tick = tick;
        Stop = stop;
    }

    public WorldEntity Origin { get; }
    public PacketWriter Payload { get; }
    public int Tick { get; }
    public bool Stop { get; }
}
