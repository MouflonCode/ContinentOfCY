using ContinentOfCY.Shared.Combat;

namespace ContinentOfCY.Game;

public static class CombatChase
{
    public static void Steer(GameWorld world, WorldEntity attacker, WorldEntity target, SkillDef skill)
    {
        world.Moves.Halt(attacker);
        if (CombatResolver.Within(attacker, target, skill.Range))
        {
            AggroSteer.Hold(attacker);
            return;
        }

        AggroSteer.Toward(attacker, target.X, target.Z);
    }
}
