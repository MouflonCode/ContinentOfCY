using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Shared.World
{
    public static class SafeAreas
    {
        public const float TownSpawnX = 0f;
        public const float TownSpawnZ = 0f;

        public static Waypoint NearestRespawn()
        {
            return TownSpawn();
        }

        public static Waypoint TownSpawn()
        {
            return new Waypoint(TownSpawnX, TownSpawnZ);
        }
    }
}
