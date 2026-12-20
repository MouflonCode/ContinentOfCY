using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class PlayerDeathService
{
    private readonly GameWorld _world;
    private readonly WalkGrid _grid;
    private readonly Random _random;
    private readonly List<WorldEntity> _respawns = new();

    public PlayerDeathService(GameWorld world, WalkGrid grid)
    {
        _world = world;
        _grid = grid;
        _random = new Random();
    }

    public IReadOnlyList<WorldEntity> Respawns => _respawns;

    public bool NoteDeath(WorldEntity target, long nowMs)
    {
        if (!PlayerDeathTicker.BeginDeath(target, nowMs))
        {
            return false;
        }

        Halt(target);
        return true;
    }

    public void Tick(WorldEntity entity, long nowMs, int lingerMs)
    {
        if (!PlayerDeathTicker.ReadyToRespawn(entity, nowMs, lingerMs))
        {
            return;
        }

        PlayerDeath.Restore(entity, _grid, _random);
        _world.MoveHash(entity);
        Halt(entity);
        _respawns.Add(entity);
    }

    public void BeginTick()
    {
        _respawns.Clear();
    }

    private void Halt(WorldEntity entity)
    {
        _world.Moves.Halt(entity);
        DropLock(entity);
    }

    private void DropLock(WorldEntity entity)
    {
        if (!_world.Locks.TryGet(entity, out var combatLock))
        {
            return;
        }

        combatLock.Active = false;
        combatLock.Chase.ClearPath();
    }
}
