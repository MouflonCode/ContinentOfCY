using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public sealed class CombatTick
{
    public CombatTick(long nowMs, List<CombatEvent> hits, List<ProjectileEvent> shots)
    {
        NowMs = nowMs;
        Hits = hits;
        Shots = shots;
    }

    public long NowMs { get; }
    public List<CombatEvent> Hits { get; }
    public List<ProjectileEvent> Shots { get; }
}
