using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public static class AggroRules
{
    public const float AggroRange = 10f;
    public const float LeashRange = 18f;
    public const float HomeRange = 24f;
    public const float HomeArrive = 0.6f;
    public const float StrikeRange = CombatResolver.AttackRange;
    public const int MinPlayerHp = 1;

    public static bool CanFight(WorldEntity entity)
    {
        return entity.Present && entity.Hp > 0;
    }

    public static bool IsPlayerTarget(WorldEntity? entity)
    {
        return entity != null && entity.Kind == EntityKind.Player && CanFight(entity);
    }

    public static bool IsIdleMonster(WorldEntity entity, AggroState aggro)
    {
        return entity.Kind == EntityKind.Monster && CanFight(entity) && aggro.Mode == AggroMode.Roam;
    }

    public static bool InAggroRange(WorldEntity monster, WorldEntity player)
    {
        return Within(monster, player, AggroRange);
    }

    public static bool CanKeepChase(WorldEntity monster, WorldEntity? player)
    {
        return IsPlayerTarget(player) && !ShouldLeash(monster, player!);
    }

    public static bool CanPull(WorldEntity monster, WorldEntity attacker)
    {
        return monster.Kind == EntityKind.Monster
            && CanFight(monster)
            && IsPlayerTarget(attacker)
            && Within(monster, attacker, LeashRange);
    }

    public static bool ShouldLeash(WorldEntity monster, WorldEntity player)
    {
        return !Within(monster, player, LeashRange) || AwayFromHome(monster);
    }

    public static bool AwayFromHome(WorldEntity monster)
    {
        return DistanceSq(monster.X, monster.Z, monster.SpawnX, monster.SpawnZ) > HomeRange * HomeRange;
    }

    public static bool NearHome(WorldEntity monster)
    {
        return DistanceSq(monster.X, monster.Z, monster.SpawnX, monster.SpawnZ) <= HomeArrive * HomeArrive;
    }

    public static bool InStrikeRange(WorldEntity monster, WorldEntity player)
    {
        return Within(monster, player, StrikeRange);
    }

    public static bool Within(WorldEntity a, WorldEntity b, float range)
    {
        return DistanceSq(a.X, a.Z, b.X, b.Z) <= range * range;
    }

    public static float DistanceSq(float ax, float az, float bx, float bz)
    {
        var dx = ax - bx;
        var dz = az - bz;
        return (dx * dx) + (dz * dz);
    }
}
