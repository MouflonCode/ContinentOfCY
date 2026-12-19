using ContinentOfCY.Shared.Combat;

namespace ContinentOfCY.Game;

public static class MovementTicker
{
    public const float Speed = 6f;

    public static bool Step(WorldEntity entity, float deltaSeconds)
    {
        var dx = entity.DestX - entity.X;
        var dz = entity.DestZ - entity.Z;
        var distance = MathF.Sqrt(dx * dx + dz * dz);
        if (distance <= 0.05f)
        {
            entity.X = entity.DestX;
            entity.Z = entity.DestZ;
            return false;
        }

        entity.Yaw = CombatFacing.YawToward(new CombatPoint(entity.X, entity.Z), new CombatPoint(entity.DestX, entity.DestZ));
        var step = MathF.Min(distance, WalkSpeed(entity) * deltaSeconds);
        entity.X += dx / distance * step;
        entity.Z += dz / distance * step;
        return true;
    }

    public static float WalkSpeed(WorldEntity entity)
    {
        return entity.MoveSpeed > 0f ? entity.MoveSpeed : Speed;
    }
}
