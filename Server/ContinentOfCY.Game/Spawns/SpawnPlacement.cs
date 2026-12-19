namespace ContinentOfCY.Game;

public static class SpawnPlacement
{
    public static (float X, float Z) At(SpawnPoint spawn, int index)
    {
        if (spawn.Count <= 1 || spawn.Radius <= 0f)
        {
            return (spawn.X, spawn.Z);
        }

        var angle = (MathF.PI * 2f * index) / spawn.Count;
        return (Clamp(spawn.X + (MathF.Cos(angle) * spawn.Radius)), Clamp(spawn.Z + (MathF.Sin(angle) * spawn.Radius)));
    }

    private static float Clamp(float value)
    {
        return Math.Clamp(value, -SpawnLimits.MapBound, SpawnLimits.MapBound);
    }
}
