using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Equipment;
using ContinentOfCY.Shared.Inventory;

public static class StanceLoadout
{
    public static string MainHandFor(byte stance)
    {
        if (stance == WeaponStance.Melee)
        {
            return ItemKey.PlaceholderSword;
        }

        if (stance == WeaponStance.Bow)
        {
            return ItemKey.PlaceholderBow;
        }

        return string.Empty;
    }

    public static void WriteMainHand(EquipmentLoadout loadout, byte stance)
    {
        loadout.Set(EquipmentSlot.MainHand, MainHandFor(stance));
    }
}
