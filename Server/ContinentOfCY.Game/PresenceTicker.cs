using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public static class PresenceTicker
{
    public static bool BeginDeath(WorldEntity entity, long nowMs)
    {
        if (!CanDie(entity))
        {
            return false;
        }

        entity.DiedAtMs = nowMs;
        return true;
    }

    public static PresencePulse? Step(WorldEntity entity, long nowMs, int lingerMs, int respawnDelayMs)
    {
        if (!Waiting(entity))
        {
            return null;
        }

        if (ShouldUnspawn(entity, nowMs, lingerMs))
        {
            entity.Present = false;
            return new PresencePulse(entity, false);
        }

        if (ShouldRespawn(entity, nowMs, respawnDelayMs))
        {
            Restore(entity);
            return new PresencePulse(entity, true);
        }

        return null;
    }

    private static bool CanDie(WorldEntity entity)
    {
        return entity.Kind == EntityKind.Monster && entity.Present && entity.Hp <= 0 && entity.DiedAtMs == 0;
    }

    private static bool Waiting(WorldEntity entity)
    {
        return entity.Kind == EntityKind.Monster && entity.DiedAtMs > 0;
    }

    private static bool ShouldUnspawn(WorldEntity entity, long nowMs, int lingerMs)
    {
        return entity.Present && CombatTiming.IsReady(nowMs, entity.DiedAtMs + lingerMs);
    }

    private static bool ShouldRespawn(WorldEntity entity, long nowMs, int respawnDelayMs)
    {
        return !entity.Present && CombatTiming.IsReady(nowMs, entity.DiedAtMs + respawnDelayMs);
    }

    private static void Restore(WorldEntity entity)
    {
        entity.Hp = entity.MaxHp;
        entity.Mp = entity.MaxMp;
        entity.X = entity.SpawnX;
        entity.Z = entity.SpawnZ;
        entity.DestX = entity.SpawnX;
        entity.DestZ = entity.SpawnZ;
        entity.Present = true;
        entity.DiedAtMs = 0;
        entity.LastHitPlayerId = 0;
    }
}
