using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class RoamService
{
    public const int SearchBudget = 64;
    private readonly GameWorld _world;
    private readonly PathFinder _paths;
    private readonly Random _random = new();
    private readonly List<WorldEntity> _entities = new();
    private readonly List<Waypoint> _found = new();

    public RoamService(GameWorld world, PathFinder paths)
    {
        _world = world;
        _paths = paths;
    }

    public void Tick(long nowMs)
    {
        _world.CopyEntities(_entities);
        var searches = 0;
        foreach (var entity in _entities)
        {
            searches += Think(entity, nowMs, searches);
        }
    }

    public void Halt(WorldEntity entity)
    {
        if (!_world.TryRoam(entity.Id, out var roam))
        {
            return;
        }

        roam.ClearPath();
        PathFollower.Aim(entity, roam.Cursor);
    }

    private int Think(WorldEntity entity, long nowMs, int searches)
    {
        if (entity.Kind != EntityKind.Monster)
        {
            return 0;
        }

        if (!TryReadyRoam(entity, out var roam))
        {
            HaltIfIdle(entity);
            return 0;
        }

        PathFollower.Aim(entity, roam.Cursor);
        if (!Ready(roam, nowMs) || searches >= SearchBudget)
        {
            return 0;
        }

        AssignPath(entity, roam);
        roam.NextThinkMs = RoamClock.NextThinkMs(nowMs, entity.Id);
        return 1;
    }

    private void AssignPath(WorldEntity entity, RoamState roam)
    {
        var goal = RoamPicker.Next(entity, _random);
        var query = new PathQuery(new Waypoint(entity.X, entity.Z), goal);
        if (!_paths.TryFind(query, _found))
        {
            return;
        }

        roam.ClearPath();
        roam.Path.AddRange(_found);
        PathFollower.Aim(entity, roam.Cursor);
    }

    private void HaltIfIdle(WorldEntity entity)
    {
        if (entity.Kind == EntityKind.Monster && !IsBusy(entity))
        {
            Halt(entity);
        }
    }

    private bool TryReadyRoam(WorldEntity entity, out RoamState roam)
    {
        roam = null!;
        if (IsBusy(entity) || !CanRoam(entity))
        {
            return false;
        }

        return _world.TryRoam(entity.Id, out roam);
    }

    private bool IsBusy(WorldEntity entity)
    {
        return _world.TryAggro(entity.Id, out var aggro) && aggro.Busy;
    }

    private static bool CanRoam(WorldEntity entity)
    {
        return entity.Kind == EntityKind.Monster
            && entity.Present
            && entity.Hp > 0
            && entity.RoamRadius > 0f;
    }

    private static bool Ready(RoamState roam, long nowMs)
    {
        return !roam.HasPath || nowMs >= roam.NextThinkMs;
    }
}
