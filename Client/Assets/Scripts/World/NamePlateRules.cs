using ContinentOfCY.Shared.Messages;

public static class NamePlateRules
{
    public const float CombatRevealSeconds = 5f;

    public static bool AlwaysVisible(byte kind)
    {
        return kind != EntityKind.Monster;
    }

    public static bool Show(EntityNamePlate plate, bool hovered, bool targeted, bool inCombat)
    {
        if (!plate.Alive)
        {
            return false;
        }

        if (plate.AlwaysVisible)
        {
            return true;
        }

        return AnyMonsterCue(hovered, targeted, inCombat);
    }

    private static bool AnyMonsterCue(bool hovered, bool targeted, bool inCombat)
    {
        if (hovered)
        {
            return true;
        }

        if (targeted)
        {
            return true;
        }

        return inCombat;
    }
}
