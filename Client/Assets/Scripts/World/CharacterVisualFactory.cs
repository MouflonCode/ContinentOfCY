using ContinentOfCY.Shared.Combat;
using UnityEngine;

public static class CharacterVisualFactory
{
    public static CharacterVisualBinder Attach(Transform entityRoot, CharacterAppearanceData data)
    {
        var visual = CreateVisual(entityRoot);
        var binder = visual.gameObject.AddComponent<CharacterVisualBinder>();
        BindAppearance(visual, binder);
        BindSockets(visual, binder);
        BindAnim(visual, binder);
        binder.ApplyAppearance(data);
        binder.ApplyStance(WeaponStance.Unarmed);
        return binder;
    }

    public static Transform CreateVisual(Transform parent)
    {
        var visual = new GameObject(MountSocket.RiderName).transform;
        visual.SetParent(parent, false);
        visual.localPosition = Vector3.zero;
        visual.localRotation = Quaternion.identity;
        visual.localScale = Vector3.one;
        return visual;
    }

    private static void BindAppearance(Transform visual, CharacterVisualBinder binder)
    {
        var look = AppearanceCatalogSO.LoadOrCreate();
        var modular = ModularAppearanceCatalogSO.Load();
        if (modular != null && modular.HasBodies())
        {
            var modularAppearance = visual.gameObject.AddComponent<ModularAppearanceRenderer>();
            modularAppearance.Bind(look, modular);
            binder.Appearance = modularAppearance;
            return;
        }

        var appearance = visual.gameObject.AddComponent<PlaceholderAppearanceRenderer>();
        appearance.Bind(look);
        binder.Appearance = appearance;
    }

    private static void BindSockets(Transform visual, CharacterVisualBinder binder)
    {
        var sockets = visual.gameObject.AddComponent<CharacterSocketRig>();
        sockets.Bind(ItemVisualCatalogSO.LoadOrCreate(), binder.Appearance);
        binder.Sockets = sockets;
    }

    private static void BindAnim(Transform visual, CharacterVisualBinder binder)
    {
        visual.gameObject.AddComponent<CombatPulse>();
        var anim = visual.gameObject.AddComponent<PlaceholderCharacterAnimPlayer>();
        anim.Bind(CharacterAnimCatalogSO.LoadOrCreate());
        binder.Anim = anim;
    }
}
