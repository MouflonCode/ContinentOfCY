using ContinentOfCY.Shared.Combat;
using UnityEngine;

public sealed class CharacterVisualBinder : MonoBehaviour
{
    public PlaceholderAppearanceRenderer Appearance;
    public CharacterSocketRig Sockets;
    public PlaceholderCharacterAnimPlayer Anim;
    public CharacterAppearanceData AppearanceData;
    public EquipmentLoadout Loadout = new EquipmentLoadout();

    public void ApplyAppearance(CharacterAppearanceData data)
    {
        AppearanceData = data;
        if (Appearance != null)
        {
            Appearance.ApplyAppearance(data);
        }

        ApplyLoadout(Loadout);
    }

    public void ApplyLoadout(EquipmentLoadout loadout)
    {
        Loadout = loadout ?? new EquipmentLoadout();
        if (Sockets != null)
        {
            Sockets.Apply(Loadout);
        }
    }

    public void ApplyStance(byte stance)
    {
        StanceLoadout.WriteMainHand(Loadout, stance);
        ApplyLoadout(Loadout);
    }

    public void RestoreLook()
    {
        ApplyAppearance(AppearanceData);
    }

    public void ClearLoadout()
    {
        Loadout.Clear();
        ApplyStance(WeaponStance.Unarmed);
    }
}
