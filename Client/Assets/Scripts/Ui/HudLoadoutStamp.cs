using ContinentOfCY.Shared.Equipment;

public static class HudLoadoutStamp
{
    public static int Hash(EquipmentLoadout loadout)
    {
        if (loadout == null)
        {
            return 0;
        }

        var hash = 17;
        for (byte slot = 0; slot < EquipmentSlot.Count; slot++)
        {
            hash = hash * 31 + KeyHash(loadout.Get(slot));
        }

        return hash;
    }

    private static int KeyHash(string itemKey)
    {
        return string.IsNullOrEmpty(itemKey) ? 0 : itemKey.GetHashCode();
    }

    public static bool SameLook(CharacterAppearanceData left, CharacterAppearanceData right)
    {
        return left.Gender == right.Gender
            && left.Skin == right.Skin
            && left.EyeColor == right.EyeColor
            && left.HairColor == right.HairColor
            && left.HairStyle == right.HairStyle;
    }
}
