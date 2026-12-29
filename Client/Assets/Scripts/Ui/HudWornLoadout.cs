using ContinentOfCY.Shared.Equipment;
using ContinentOfCY.Shared.Inventory;

public static class HudWornLoadout
{
    public static void Write(EquipmentLoadout loadout, EquipmentWear wear)
    {
        if (loadout == null)
        {
            return;
        }

        for (byte slot = 0; slot < EquipmentSlot.Count; slot++)
        {
            loadout.Set(slot, wear != null ? wear.Key(slot) : string.Empty);
        }
    }
}
