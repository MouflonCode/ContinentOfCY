using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.World;

namespace ContinentOfCY.Game;

public static class PlayerMoveGait
{
    public static float Speed(WorldEntity entity, float deltaSeconds)
    {
        if (entity.Kind != EntityKind.Player)
        {
            return MovementTicker.WalkSpeed(entity);
        }

        entity.FieldMoveSeconds = PlayerGait.NextFieldSeconds(
            entity.X,
            entity.Z,
            entity.FieldMoveSeconds,
            deltaSeconds);
        return PlayerGait.Speed(entity.X, entity.Z, entity.FieldMoveSeconds);
    }

    public static void Rest(WorldEntity entity)
    {
        if (entity.Kind == EntityKind.Player)
        {
            entity.FieldMoveSeconds = 0f;
        }
    }
}
