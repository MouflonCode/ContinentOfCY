namespace ContinentOfCY.Shared.Presence
{
    public static class PresenceTiming
    {
        public const int DefaultDeathLingerMs = 2000;
        public const int DefaultRespawnDelayMs = 5000;

        public static int EffectiveLingerMs(int deathLingerMs)
        {
            return deathLingerMs < 0 ? 0 : deathLingerMs;
        }

        public static int EffectiveRespawnDelayMs(int deathLingerMs, int respawnDelayMs)
        {
            var linger = EffectiveLingerMs(deathLingerMs);
            var delay = respawnDelayMs < 0 ? 0 : respawnDelayMs;
            return delay < linger ? linger : delay;
        }
    }
}
