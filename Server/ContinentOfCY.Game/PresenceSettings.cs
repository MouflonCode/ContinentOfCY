using ContinentOfCY.Persistence;
using ContinentOfCY.Shared.Presence;

namespace ContinentOfCY.Game;

public sealed class PresenceSettings
{
    public PresenceSettings(int deathLingerMs, int respawnDelayMs)
    {
        DeathLingerMs = PresenceTiming.EffectiveLingerMs(deathLingerMs);
        RespawnDelayMs = PresenceTiming.EffectiveRespawnDelayMs(DeathLingerMs, respawnDelayMs);
    }

    public int DeathLingerMs { get; }
    public int RespawnDelayMs { get; }

    public static PresenceSettings FromEnv()
    {
        return new PresenceSettings(
            Env.GetInt("DEATH_LINGER_MS", PresenceTiming.DefaultDeathLingerMs),
            Env.GetInt("RESPAWN_DELAY_MS", PresenceTiming.DefaultRespawnDelayMs));
    }
}
