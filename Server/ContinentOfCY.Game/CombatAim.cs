using ContinentOfCY.Shared.Combat;

namespace ContinentOfCY.Game;

public static class CombatAim
{
    public static void Turn(WorldEntity attacker, WorldEntity target, SkillDef skill, float deltaSeconds)
    {
        if (!CombatFacing.NeedsFacing(skill))
        {
            return;
        }

        Face(attacker, target, deltaSeconds);
    }

    public static bool Ready(WorldEntity attacker, WorldEntity target, SkillDef skill)
    {
        return !CombatFacing.NeedsFacing(skill) || Facing(attacker, target);
    }

    public static void Face(WorldEntity attacker, WorldEntity target, float deltaSeconds)
    {
        attacker.Yaw = CombatFacing.TurnTowardTarget(Pose(attacker), Point(target), deltaSeconds);
    }

    public static bool Facing(WorldEntity attacker, WorldEntity target)
    {
        return CombatFacing.IsFacing(Pose(attacker), Point(target));
    }

    private static FacingPose Pose(WorldEntity entity)
    {
        return new FacingPose(entity.Yaw, Point(entity));
    }

    private static CombatPoint Point(WorldEntity entity)
    {
        return new CombatPoint(entity.X, entity.Z);
    }
}
