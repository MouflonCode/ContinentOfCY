using System.Collections.Generic;
using UnityEngine;

public sealed class ModularOutfitMount
{
    private readonly List<SkinSlot> _skins = new List<SkinSlot>();

    public Transform Root;
    public byte Gender;

    public static ModularOutfitMount Attach(Transform parent, Transform body, GameObject prefab, byte gender)
    {
        var mount = new ModularOutfitMount();
        mount.Gender = gender;
        if (prefab == null || body == null)
        {
            return mount;
        }

        mount.Root = Spawn(parent, prefab);
        mount.Bind(body);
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

        _skins.Clear();
    }

    public void SetVisible(bool visible)
    {
        if (Root != null)
        {
            Root.gameObject.SetActive(visible);
        }
    }

    public void TintSkin(Texture map)
    {
        for (var i = 0; i < _skins.Count; i++)
        {
            ModularLookTint.SkinSlot(_skins[i].Renderer, _skins[i].Index, map);
        }
    }

    private void Bind(Transform body)
    {
        var skins = Root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        for (var i = 0; i < skins.Length; i++)
        {
            BindSkin(skins[i], body);
        }
    }

    private void BindSkin(SkinnedMeshRenderer skin, Transform body)
    {
        skin.bones = ModularBoneMap.Remap(skin.bones, body);
        skin.rootBone = ModularBoneMap.Find(body, "root");
        CollectSkin(skin);
    }

    private void CollectSkin(SkinnedMeshRenderer skin)
    {
        var mats = skin.sharedMaterials;
        for (var i = 0; i < mats.Length; i++)
        {
            if (IsSkin(mats[i]))
            {
                _skins.Add(new SkinSlot { Renderer = skin, Index = i });
            }
        }
    }

    private static Transform Spawn(Transform parent, GameObject prefab)
    {
        var instance = Object.Instantiate(prefab, parent, false);
        instance.name = "ModularOutfit";
        instance.transform.localPosition = new Vector3(0f, -0.9f, 0f);
        instance.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        instance.transform.localScale = Vector3.one;
        return instance.transform;
    }

    private static void HideArmature(Transform outfitRoot)
    {
        var armature = ModularBoneMap.Find(outfitRoot, "Armature");
        if (armature != null)
        {
            armature.gameObject.SetActive(false);
        }
    }

    private static bool IsSkin(Material material)
    {
        return material != null && material.name.Contains("Regular");
    }

    private struct SkinSlot
    {
        public Renderer Renderer;
        public int Index;
    }
}
