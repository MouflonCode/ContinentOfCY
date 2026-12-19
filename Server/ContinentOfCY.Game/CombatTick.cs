using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public sealed class CombatTick
{
    public CombatTick(long nowMs, float deltaSeconds, List<CombatEvent> hits, List<ProjectileEvent> shots)
    {
        NowMs = nowMs;
        DeltaSeconds = deltaSeconds;
        Hits = hits;
        Shots = shots;
    }

    public long NowMs { get; }
    public float DeltaSeconds { get; }
    public List<CombatEvent> Hits { get; }
    public List<ProjectileEvent> Shots { get; }
}
