using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Equipment;

public static class StanceLoadout
{
    public static int MainHandFor(byte stance)
    {
        if (stance == WeaponStance.Melee)
        {
            return VisualItemId.PlaceholderSword;
        }

        if (stance == WeaponStance.Bow)
        {
            return VisualItemId.PlaceholderBow;
        }

        return VisualItemId.None;
    }

    public static void WriteMainHand(EquipmentLoadout loadout, byte stance)
    {
        loadout.Set(EquipmentSlot.MainHand, MainHandFor(stance));
    }
}
