namespace ContinentOfCY.Game;

public sealed class LiveGameConfig
{
    public LiveGameConfig(
        CombatSettings combat,
        PresenceSettings presence,
        ExpSettings exp,
        TickStatsSettings ticks)
    {
        Combat = combat;
        Presence = presence;
        Exp = exp;
        Ticks = ticks;
    }

    public CombatSettings Combat { get; }
    public PresenceSettings Presence { get; }
    public ExpSettings Exp { get; }
    public TickStatsSettings Ticks { get; }

    public void Apply(GameConfig values)
    {
        Combat.Apply(values.AttackCooldownMs, values.MinAttackCooldownMs);
        Presence.Apply(values.DeathLingerMs, values.RespawnDelayMs);
        Exp.Apply(values.ExpRate);
        Ticks.Apply(values.TickStats);
    }
}
