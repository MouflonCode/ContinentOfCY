using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public static class CombatLaunch
{
    public static ProjectileEvent Shot(WorldEntity attacker, WorldEntity target, SkillDef skill, int travelMs)
    {
        return new ProjectileEvent
        {
            AttackerId = attacker.Id,
            TargetId = target.Id,
            SkillId = skill.Id,
            TravelMs = travelMs
        };
    }

    public static int TravelMs(WorldEntity attacker, WorldEntity target, SkillDef skill)
    {
        var distance = CombatRange.Distance(new CombatPoint(attacker.X, attacker.Z), new CombatPoint(target.X, target.Z));
        return CombatRange.TravelMs(distance, skill.ProjectileSpeed);
    }
}
