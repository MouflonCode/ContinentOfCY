using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class CombatApply
{
    public CombatApply(PresenceService presence, AggroService aggro, WalkGrid grid, long nowMs)
    {
        Presence = presence;
        Aggro = aggro;
        Grid = grid;
        NowMs = nowMs;
    }

    public PresenceService Presence { get; }
    public AggroService Aggro { get; }
    public WalkGrid Grid { get; }
    public long NowMs { get; }
}
