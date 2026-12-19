using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class AggroCombat
{
    private readonly GameWorld _world;
    private readonly RoamService _roam;
    private readonly CombatSettings _combat;
    private readonly AggroBook _book;
    private readonly ChasePath _chase;

    public AggroCombat(GameWorld world, RoamService roam, CombatSettings combat, AggroBook book, ChasePath chase)
    {
        _world = world;
        _roam = roam;
        _combat = combat;
        _book = book;
        _chase = chase;
    }

    public void Think(WorldEntity monster, AggroState aggro, long nowMs, List<CombatEvent> hits)
    {
        if (aggro.Mode == AggroMode.Return)
        {
            TickReturn(monster, aggro);
            return;
        }

        TickChase(monster, aggro, nowMs, hits);
    }

    public void BeginChase(WorldEntity monster, AggroState aggro, WorldEntity target)
    {
        aggro.Chase(target.Id);
        _book.Remember(monster.Id);
        _roam.Halt(monster);
        WalkToward(monster, aggro, CombatResolver.Point(target));
    }

    private void TickChase(WorldEntity monster, AggroState aggro, long nowMs, List<CombatEvent> hits)
    {
        var target = _world.Find(aggro.TargetId);
        if (!AggroRules.CanKeepChase(monster, target))
        {
            BeginReturn(monster, aggro);
            return;
        }

        CloseOrStrike(monster, aggro, target!, new StrikeTick(nowMs, hits));
    }

    private void CloseOrStrike(WorldEntity monster, AggroState aggro, WorldEntity target, StrikeTick tick)
    {
        if (AggroRules.CanStrike(monster, target, _chase.Grid))
        {
            Strike(monster, target, tick);
            return;
        }

        WalkToward(monster, aggro, CombatResolver.Point(target));
    }

    private void TickReturn(WorldEntity monster, AggroState aggro)
    {
        if (AggroRules.NearHome(monster))
        {
            FinishReturn(monster, aggro);
            return;
        }

        WalkToward(monster, aggro, Home(monster));
    }

    private void WalkToward(WorldEntity monster, AggroState aggro, Waypoint goal)
    {
        _chase.Toward(monster, goal, aggro.Walk);
    }

    private void Strike(WorldEntity monster, WorldEntity target, StrikeTick tick)
    {
        AggroSteer.Hold(monster);
        CombatAim.Face(monster, target, 0.05f);
        if (!CombatAim.Facing(monster, target))
        {
            return;
        }

        var hit = MonsterStrike.TryHit(monster, target, _combat, new MonsterSwing(_chase.Grid, tick.NowMs));
        if (hit == null)
        {
            return;
        }

        tick.Hits.Add(hit);
    }

    private void BeginReturn(WorldEntity monster, AggroState aggro)
    {
        aggro.BeginReturn();
        WalkToward(monster, aggro, Home(monster));
        _book.Remember(monster.Id);
    }

    private void FinishReturn(WorldEntity monster, AggroState aggro)
    {
        aggro.Drop();
        _book.Forget(monster.Id);
        AggroSteer.Hold(monster);
        _roam.Halt(monster);
    }

    private static Waypoint Home(WorldEntity monster)
    {
        return new Waypoint(monster.SpawnX, monster.SpawnZ);
    }

    private readonly record struct StrikeTick(long NowMs, List<CombatEvent> Hits);
}
