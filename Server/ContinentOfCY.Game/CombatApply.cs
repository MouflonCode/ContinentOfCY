namespace ContinentOfCY.Game;

public sealed class CombatApply
{
    public CombatApply(PresenceService presence, AggroService aggro, long nowMs)
    {
        Presence = presence;
        Aggro = aggro;
        NowMs = nowMs;
    }

    public PresenceService Presence { get; }
    public AggroService Aggro { get; }
    public long NowMs { get; }
}
