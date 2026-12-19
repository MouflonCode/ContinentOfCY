using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class CombatChase
{
    private readonly GameWorld _world;
    private readonly ChasePath _chase;

    public CombatChase(GameWorld world, ChasePath chase)
    {
        _world = world;
        _chase = chase;
    }

    public void Steer(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatLock combatLock)
    {
        _world.Moves.Halt(attacker);
        if (AttackStand.CanFire(_chase.Grid, CombatResolver.Point(attacker), CombatResolver.Point(target), skill.Range))
        {
            Hold(attacker, combatLock);
            return;
        }

        WalkToStand(attacker, target, skill, combatLock);
    }

    private void WalkToStand(WorldEntity attacker, WorldEntity target, SkillDef skill, CombatLock combatLock)
    {
        if (!AttackStand.TryFind(_chase.Grid, CombatResolver.Point(attacker), CombatResolver.Point(target), skill.Range, out var stand))
        {
            Hold(attacker, combatLock);
            return;
        }

        _chase.Toward(attacker, stand, combatLock.Chase);
    }

    private static void Hold(WorldEntity attacker, CombatLock combatLock)
    {
        combatLock.Chase.ClearPath();
        AggroSteer.Hold(attacker);
    }
}
