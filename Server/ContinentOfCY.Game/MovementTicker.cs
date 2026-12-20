using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.World;

namespace ContinentOfCY.Game;

public static class MovementTicker
{
    public const float Speed = PlayerGait.WalkSpeed;

    public static bool Step(WorldEntity entity, float deltaSeconds)
    {
        var dx = entity.DestX - entity.X;
        var dz = entity.DestZ - entity.Z;
        var distance = MathF.Sqrt(dx * dx + dz * dz);
        if (distance <= 0.05f)
        {
            Arrive(entity);
            return false;
        }

        entity.Yaw = CombatFacing.YawToward(new CombatPoint(entity.X, entity.Z), new CombatPoint(entity.DestX, entity.DestZ));
        var step = MathF.Min(distance, PlayerMoveGait.Speed(entity, deltaSeconds) * deltaSeconds);
        entity.X += dx / distance * step;
        entity.Z += dz / distance * step;
        return true;
    }

    private static void Arrive(WorldEntity entity)
    {
        entity.X = entity.DestX;
        entity.Z = entity.DestZ;
        PlayerMoveGait.Rest(entity);
    }

    public static float WalkSpeed(WorldEntity entity)
    {
        return entity.MoveSpeed > 0f ? entity.MoveSpeed : Speed;
    }
}
