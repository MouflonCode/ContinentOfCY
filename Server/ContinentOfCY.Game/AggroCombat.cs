using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public sealed class AggroCombat
{
    private readonly GameWorld _world;
    private readonly RoamService _roam;
    private readonly CombatSettings _combat;
    private readonly AggroBook _book;

    public AggroCombat(GameWorld world, RoamService roam, CombatSettings combat, AggroBook book)
    {
        _world = world;
        _roam = roam;
        _combat = combat;
        _book = book;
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
        AggroSteer.Toward(monster, target.X, target.Z);
    }

    private void TickChase(WorldEntity monster, AggroState aggro, long nowMs, List<CombatEvent> hits)
    {
        var target = _world.Find(aggro.TargetId);
        if (!AggroRules.CanKeepChase(monster, target))
        {
            BeginReturn(monster, aggro);
            return;
        }

        CloseOrStrike(monster, target!, nowMs, hits);
    }

    private void CloseOrStrike(WorldEntity monster, WorldEntity target, long nowMs, List<CombatEvent> hits)
    {
        if (AggroRules.InStrikeRange(monster, target))
        {
            Strike(monster, target, nowMs, hits);
            return;
        }

        AggroSteer.Toward(monster, target.X, target.Z);
    }

    private void TickReturn(WorldEntity monster, AggroState aggro)
    {
        if (AggroRules.NearHome(monster))
        {
            FinishReturn(monster, aggro);
            return;
        }

        AggroSteer.Home(monster);
    }

    private void Strike(WorldEntity monster, WorldEntity target, long nowMs, List<CombatEvent> hits)
    {
        AggroSteer.Hold(monster);
        var hit = MonsterStrike.TryHit(monster, target, _combat, nowMs);
        if (hit == null)
        {
            return;
        }

        hits.Add(hit);
    }

    private void BeginReturn(WorldEntity monster, AggroState aggro)
    {
        aggro.BeginReturn();
        AggroSteer.Home(monster);
        _book.Remember(monster.Id);
    }

    private void FinishReturn(WorldEntity monster, AggroState aggro)
    {
        aggro.Drop();
        _book.Forget(monster.Id);
        AggroSteer.Hold(monster);
        _roam.Halt(monster);
    }
}
