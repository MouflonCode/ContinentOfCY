using System;

namespace ContinentOfCY.Shared.Combat
{
    public static class CombatFacing
    {
        public const float ConeRadians = 0.2617994f;
        public const float TurnRadiansPerSecond = 16f;
        private const float MinDelta = 0.000001f;
        private const float Pi = 3.1415927f;
        private const float TwoPi = 6.2831855f;

        public static bool NeedsFacing(SkillDef skill)
        {
            return skill != null && IsTargetedDelivery(skill.Delivery);
        }

        private static bool IsTargetedDelivery(byte delivery)
        {
            return delivery == SkillDelivery.Melee
                || delivery == SkillDelivery.Projectile
                || delivery == SkillDelivery.Line;
        }

        public static bool HasDirection(CombatPoint from, CombatPoint to)
        {
            return DistanceSq(from, to) >= MinDelta;
        }

        public static float YawToward(CombatPoint from, CombatPoint to)
        {
            return (float)Math.Atan2(to.X - from.X, to.Z - from.Z);
        }

        public static bool IsFacing(FacingPose pose, CombatPoint target)
        {
            if (!HasDirection(pose.Point, target))
            {
                return true;
            }

            return AbsDelta(pose.Yaw, YawToward(pose.Point, target)) <= ConeRadians;
        }

        public static float TurnTowardTarget(FacingPose pose, CombatPoint target, float deltaSeconds)
        {
            if (!HasDirection(pose.Point, target))
            {
                return pose.Yaw;
            }

            return TurnToward(pose.Yaw, YawToward(pose.Point, target), deltaSeconds);
        }

        public static float TurnToward(float yaw, float targetYaw, float deltaSeconds)
        {
            var delta = Wrap(targetYaw - yaw);
            var maxStep = TurnRadiansPerSecond * Positive(deltaSeconds);
            if (delta > maxStep)
            {
                return Wrap(yaw + maxStep);
            }

            if (delta < -maxStep)
            {
                return Wrap(yaw - maxStep);
            }

            return Wrap(targetYaw);
        }

        public static float AbsDelta(float fromYaw, float toYaw)
        {
            return Math.Abs(Wrap(toYaw - fromYaw));
        }

        public static float Wrap(float yaw)
        {
            while (yaw > Pi)
            {
                yaw -= TwoPi;
            }

            while (yaw < -Pi)
            {
                yaw += TwoPi;
            }

            return yaw;
        }

        private static float DistanceSq(CombatPoint from, CombatPoint to)
        {
            var dx = to.X - from.X;
            var dz = to.Z - from.Z;
            return (dx * dx) + (dz * dz);
        }

        private static float Positive(float deltaSeconds)
        {
            return deltaSeconds < 0f ? 0f : deltaSeconds;
        }
    }
}
