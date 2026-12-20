using UnityEngine;

public sealed class ModularHairMount
{
    public Transform Root;
    public Renderer Hair;
    public byte Style;
    public byte Gender;

    public static ModularHairMount Attach(Transform parent, Transform body, GameObject prefab, CharacterAppearanceData data)
    {
        var mount = new ModularHairMount();
        mount.Gender = data.Gender;
        mount.Style = data.HairStyle;
        if (prefab == null || body == null)
        {
            return mount;
        }

        mount.Root = Spawn(parent, prefab);
        mount.Hair = Bind(mount.Root, body);
        HideArmature(mount.Root);
        return mount;
    }

    public void Clear()
    {
        if (Root != null)
        {
            RuntimeDestroy.Retire(Root.gameObject);
            Root = null;
        }
    }

    public void SetVisible(bool visible)
    {
        if (Root != null)
        {
            Root.gameObject.SetActive(visible);
        }
    }

    private static Transform Spawn(Transform parent, GameObject prefab)
    {
        var instance = Object.Instantiate(prefab, parent, false);
        instance.name = "ModularHair";
        instance.transform.localPosition = new Vector3(0f, -0.9f, 0f);
        instance.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        instance.transform.localScale = Vector3.one;
        return instance.transform;
    }

    private static Renderer Bind(Transform hairRoot, Transform body)
    {
        var skin = hairRoot.GetComponentInChildren<SkinnedMeshRenderer>(true);
        if (skin == null)
        {
            return hairRoot.GetComponentInChildren<Renderer>(true);
        }

        skin.bones = ModularBoneMap.Remap(skin.bones, body);
        skin.rootBone = ModularBoneMap.Find(body, "root");
        return skin;
    }

    private static void HideArmature(Transform hairRoot)
    {
        var armature = ModularBoneMap.Find(hairRoot, "Armature");
        if (armature != null)
        {
            armature.gameObject.SetActive(false);
        }
    }
}
