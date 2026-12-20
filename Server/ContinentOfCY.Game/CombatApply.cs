using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class CombatApply
{
    public CombatApply(
        PresenceService presence,
        AggroService aggro,
        WalkGrid grid,
        long nowMs,
        ICombatRoll? roll = null)
    {
        Presence = presence;
        Aggro = aggro;
        Grid = grid;
        NowMs = nowMs;
        Roll = roll ?? CombatRoll.Shared;
    }

    public PresenceService Presence { get; }
    public AggroService Aggro { get; }
    public WalkGrid Grid { get; }
    public long NowMs { get; }
    public ICombatRoll Roll { get; }
}
