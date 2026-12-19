using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public sealed class AggroService
{
    private readonly GameWorld _world;
    private readonly AggroAcquire _acquire;
    private readonly AggroBook _book = new();
    private readonly AggroCombat _combat;
    private readonly List<int> _started = new();
    private readonly List<int> _think = new();

    public AggroService(GameWorld world, RoamService roam, CombatSettings combat, ChasePath chase)
    {
        _world = world;
        _acquire = new AggroAcquire(world);
        _combat = new AggroCombat(world, roam, combat, _book, chase);
    }

    public void Tick(long nowMs, List<CombatEvent> hits)
    {
        hits.Clear();
        StartNewChases();
        ThinkBusy(nowMs, hits);
    }

    public void NoteHit(WorldEntity monster, WorldEntity attacker)
    {
        if (!AggroRules.CanPull(monster, attacker) || !TryIdleAggro(monster, out var aggro))
        {
            return;
        }

        _combat.BeginChase(monster, aggro, attacker);
    }

    public void Halt(WorldEntity entity)
    {
        if (!_world.TryAggro(entity.Id, out var aggro))
        {
            return;
        }

        aggro.Drop();
        _book.Forget(entity.Id);
        AggroSteer.Hold(entity);
    }

    private void StartNewChases()
    {
        _started.Clear();
        _acquire.Collect(_started);
        foreach (var monsterId in _started)
        {
            BeginStarted(monsterId);
        }
    }

    private void BeginStarted(int monsterId)
    {
        if (!TryBusyPair(monsterId, out var monster, out var aggro))
        {
            return;
        }

        var target = _world.Find(aggro.TargetId);
        if (!AggroRules.IsPlayerTarget(target))
        {
            Halt(monster);
            return;
        }

        _combat.BeginChase(monster, aggro, target!);
    }

    private void ThinkBusy(long nowMs, List<CombatEvent> hits)
    {
        _book.Copy(_think);
        foreach (var monsterId in _think)
        {
            ThinkMonster(monsterId, nowMs, hits);
        }
    }

    private void ThinkMonster(int monsterId, long nowMs, List<CombatEvent> hits)
    {
        if (!TryBusyPair(monsterId, out var monster, out var aggro))
        {
            _book.Forget(monsterId);
            return;
        }

        if (!AggroRules.CanFight(monster))
        {
            Halt(monster);
            return;
        }

        _combat.Think(monster, aggro, nowMs, hits);
    }

    private bool TryBusyPair(int monsterId, out WorldEntity monster, out AggroState aggro)
    {
        monster = _world.Find(monsterId)!;
        aggro = null!;
        if (monster == null || !_world.TryAggro(monsterId, out aggro))
        {
            return false;
        }

        return aggro.Busy;
    }

    private bool TryIdleAggro(WorldEntity monster, out AggroState aggro)
    {
        if (!_world.TryAggro(monster.Id, out aggro))
        {
            return false;
        }

        return aggro.Mode != AggroMode.Return;
    }
}
