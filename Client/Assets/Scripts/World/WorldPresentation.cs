using System.Collections.Generic;
using UnityEngine;

public static class WorldPresentation
{
    public static bool TryGetVisual(Dictionary<int, GameObject> entities, int entityId, out Transform visual)
    {
        visual = null;
        if (!entities.TryGetValue(entityId, out var entity))
        {
            return false;
        }

        visual = WorldEntityFactory.Visual(entity);
        return visual != null;
    }

    public static CharacterVisualBinder Binder(Dictionary<int, GameObject> entities, int entityId)
    {
        if (!entities.TryGetValue(entityId, out var body))
        {
            return null;
        }

        return WorldEntityFactory.Binder(body);
    }

    public static void SetWeaponStance(Dictionary<int, GameObject> entities, int entityId, byte stance)
    {
        var binder = Binder(entities, entityId);
        if (binder != null)
        {
            binder.ApplyStance(stance);
        }
    }

    public static void ApplyLoadout(Dictionary<int, GameObject> entities, int entityId, EquipmentLoadout loadout)
    {
        var binder = Binder(entities, entityId);
        if (binder != null)
        {
            binder.ApplyLoadout(loadout);
        }
    }

    public static void ClearLoadout(Dictionary<int, GameObject> entities, int entityId)
    {
        var binder = Binder(entities, entityId);
        if (binder != null)
        {
            binder.ClearLoadout();
        }
    }

    public static bool TryGetAppearance(Dictionary<int, GameObject> entities, int entityId, out CharacterAppearanceData data)
    {
        data = default;
        var binder = Binder(entities, entityId);
        if (binder == null)
        {
            return false;
        }

        data = binder.AppearanceData;
        return true;
    }

    public static void ApplyAppearance(Dictionary<int, GameObject> entities, int entityId, CharacterAppearanceData data)
    {
        var binder = Binder(entities, entityId);
        if (binder != null)
        {
            binder.ApplyAppearance(data);
        }
    }
}
