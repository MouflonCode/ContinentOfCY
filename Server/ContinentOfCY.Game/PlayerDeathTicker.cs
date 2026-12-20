using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public static class PlayerDeathTicker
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

    public static bool ReadyToRespawn(WorldEntity entity, long nowMs, int lingerMs)
    {
        return Waiting(entity) && CombatTiming.IsReady(nowMs, entity.DiedAtMs + lingerMs);
    }

    public static bool IsDead(WorldEntity entity)
    {
        return entity.Kind == EntityKind.Player && entity.Hp <= 0;
    }

    private static bool CanDie(WorldEntity entity)
    {
        return IsDead(entity) && entity.Present && entity.DiedAtMs == 0;
    }

    private static bool Waiting(WorldEntity entity)
    {
        return IsDead(entity) && entity.DiedAtMs > 0;
    }
}
