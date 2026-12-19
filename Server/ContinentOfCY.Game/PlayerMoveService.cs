using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class PlayerMoveService
{
    private readonly GameWorld _world;
    private readonly PathFinder _paths;
    private readonly List<WorldEntity> _entities = new();
    private readonly List<Waypoint> _found = new();

    public PlayerMoveService(GameWorld world, PathFinder paths)
    {
        _world = world;
        _paths = paths;
    }

    public void Tick()
    {
        _world.CopyEntities(_entities);
        foreach (var entity in _entities)
        {
            Steer(entity);
        }
    }

    public void Halt(WorldEntity entity)
    {
        if (!_world.Moves.TryGet(entity, out var move))
        {
            return;
        }

        Halt(entity, move);
    }

    private void Steer(WorldEntity entity)
    {
        if (entity.Kind != EntityKind.Player || !_world.Moves.TryGet(entity, out var move))
        {
            return;
        }

        if (!CanWalk(entity) || !move.Active)
        {
            Halt(entity, move);
            return;
        }

        RepathIfNeeded(entity, move);
        PathFollower.Aim(entity, move.Cursor);
    }

    private void RepathIfNeeded(WorldEntity entity, PlayerMove move)
    {
        if (!move.Dirty)
        {
            return;
        }

        move.Dirty = false;
        var query = new PathQuery(new Waypoint(entity.X, entity.Z), new Waypoint(move.GoalX, move.GoalZ));
        if (!_paths.TryFind(query, _found))
        {
            move.Cursor.ClearPath();
            return;
        }

        move.Cursor.Replace(_found);
    }

    private static void Halt(WorldEntity entity, PlayerMove move)
    {
        move.Active = false;
        move.Dirty = false;
        move.Cursor.ClearPath();
        PathFollower.Aim(entity, move.Cursor);
    }

    private static bool CanWalk(WorldEntity entity)
    {
        return entity.Present && entity.Hp > 0;
    }
}
