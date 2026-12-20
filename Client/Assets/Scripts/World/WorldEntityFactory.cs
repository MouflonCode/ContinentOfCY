using ContinentOfCY.Shared.Messages;
using UnityEngine;

public static class WorldEntityFactory
{
    public static GameObject Create(EntitySpawn spawn)
    {
        var root = CreateRoot(spawn);
        AttachVisual(root, spawn);
        AttachHud(root, spawn);
        root.AddComponent<EntityPresence>().Bind(spawn.Hp);
        return root;
    }

    public static void Refresh(GameObject root, EntitySpawn spawn)
    {
        ApplyAppearance(root, spawn);
    }

    public static CharacterVisualBinder Binder(GameObject root)
    {
        return root.GetComponentInChildren<CharacterVisualBinder>();
    }

    public static Transform Visual(GameObject root)
    {
        var rider = MountSocket.Rider(root.transform);
        if (rider != null)
        {
            return rider;
        }

        var monster = root.transform.Find("MonsterVisual");
        return monster != null ? monster : root.transform;
    }

    private static GameObject CreateRoot(EntitySpawn spawn)
    {
        var root = new GameObject(spawn.Name);
        root.AddComponent<EntityMotion>().Snap(new Vector3(spawn.X, 1f, spawn.Z), new FacingYaw(spawn.Yaw));
        root.AddComponent<EntityPickVolume>().Bind(spawn.EntityId);
        MountSocket.Ensure(root.transform);
        return root;
    }

    private static void AttachVisual(GameObject root, EntitySpawn spawn)
    {
        if (spawn.Kind == EntityKind.Monster)
        {
            MonsterVisualFactory.Attach(root.transform);
            return;
        }

        var binder = CharacterVisualFactory.Attach(root.transform, CharacterAppearanceMapper.From(spawn));
        binder.gameObject.AddComponent<CharacterLocomotion>().Bind();
    }

    private static void AttachHud(GameObject root, EntitySpawn spawn)
    {
        root.AddComponent<EntityHealthBar>().Bind(spawn.Hp, spawn.MaxHp);
        var plate = root.AddComponent<EntityNamePlate>();
        plate.Bind(spawn.EntityId, spawn.Name, NamePlateRules.AlwaysVisible(spawn.Kind), true);
        plate.SetAlive(spawn.Hp > 0);
    }

    private static void ApplyAppearance(GameObject root, EntitySpawn spawn)
    {
        var binder = Binder(root);
        if (binder == null)
        {
            return;
        }

        binder.ApplyAppearance(CharacterAppearanceMapper.From(spawn));
    }
}
