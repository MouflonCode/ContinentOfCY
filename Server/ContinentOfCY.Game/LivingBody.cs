namespace ContinentOfCY.Game;

public static class LivingBody
{
    public static bool CanAct(WorldEntity entity)
    {
        return entity.Present && entity.Hp > 0;
    }
}
