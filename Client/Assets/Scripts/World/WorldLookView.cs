using System.Collections.Generic;
using UnityEngine;

public sealed class WorldLookView
{
    private readonly Dictionary<int, GameObject> _entities;

    public WorldLookView(Dictionary<int, GameObject> entities)
    {
        _entities = entities;
    }

    public bool TryGetVisual(int entityId, out Transform visual)
    {
        return WorldPresentation.TryGetVisual(_entities, entityId, out visual);
    }

    public void SetWeaponStance(int entityId, byte stance)
    {
        WorldPresentation.SetWeaponStance(_entities, entityId, stance);
    }

    public void ApplyLoadout(int entityId, EquipmentLoadout loadout)
    {
        WorldPresentation.ApplyLoadout(_entities, entityId, loadout);
    }

    public void ClearLoadout(int entityId)
    {
        WorldPresentation.ClearLoadout(_entities, entityId);
    }

    public bool TryGetAppearance(int entityId, out CharacterAppearanceData data)
    {
        return WorldPresentation.TryGetAppearance(_entities, entityId, out data);
    }

    public CharacterVisualBinder Binder(int entityId)
    {
        return WorldPresentation.Binder(_entities, entityId);
    }

    public void ApplyAppearance(int entityId, CharacterAppearanceData data)
    {
        WorldPresentation.ApplyAppearance(_entities, entityId, data);
    }
}
