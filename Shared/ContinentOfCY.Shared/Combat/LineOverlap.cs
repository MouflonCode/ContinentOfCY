using System;

namespace ContinentOfCY.Shared.Combat
{
    public static class LineOverlap
    {
        public const float BodyRadius = 0.5f;

        public static bool Hits(CombatPoint body, CombatPoint start, CombatPoint end, float width)
        {
            return DistanceToSegment(body, start, end) <= Reach(width);
        }

        public static float Along(CombatPoint body, CombatPoint start, CombatPoint end)
        {
            var dx = end.X - start.X;
            var dz = end.Z - start.Z;
            var lengthSq = (dx * dx) + (dz * dz);
            if (lengthSq <= 0.0001f)
            {
                return 0f;
            }

            return Clamp01((((body.X - start.X) * dx) + ((body.Z - start.Z) * dz)) / lengthSq);
        }

        private static float DistanceToSegment(CombatPoint body, CombatPoint start, CombatPoint end)
        {
            var t = Along(body, start, end);
            var x = start.X + ((end.X - start.X) * t);
            var z = start.Z + ((end.Z - start.Z) * t);
            return CombatRange.Distance(body, new CombatPoint(x, z));
        }

        private static float Reach(float width)
        {
            var half = width * 0.5f;
            return (half < 0.05f ? 0.05f : half) + BodyRadius;
        }

        private static float Clamp01(float value)
        {
            if (value < 0f)
            {
                return 0f;
            }

            return value > 1f ? 1f : value;
        }
    }
}
