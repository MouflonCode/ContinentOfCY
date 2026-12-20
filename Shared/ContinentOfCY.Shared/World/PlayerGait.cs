namespace ContinentOfCY.Shared.World
{
    public static class PlayerGait
    {
        public const float WalkSpeed = 6f;
        public const float RunSpeed = 9f;
        public const float RunAfterSeconds = 1.5f;

        public static float NextFieldSeconds(float x, float z, float fieldMoveSeconds, float deltaSeconds)
        {
            if (TownBounds.Contains(x, z))
            {
                return 0f;
            }

            return fieldMoveSeconds + deltaSeconds;
        }

        public static float Speed(float x, float z, float fieldMoveSeconds)
        {
            return Running(x, z, fieldMoveSeconds) ? RunSpeed : WalkSpeed;
        }

        public static bool Running(float x, float z, float fieldMoveSeconds)
        {
            return !TownBounds.Contains(x, z) && fieldMoveSeconds >= RunAfterSeconds;
        }
    }
}
