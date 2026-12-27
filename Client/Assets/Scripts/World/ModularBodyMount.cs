using UnityEngine;

public sealed class ModularBodyMount
{
    public Transform Root;
    public Renderer Body;
    public Renderer Eyes;
    public Renderer Brows;
    public byte Gender;

    public static ModularBodyMount Attach(Transform parent, GameObject prefab, byte gender, Mesh head)
    {
        var mount = new ModularBodyMount();
        mount.Gender = gender;
        mount.Root = Spawn(parent, prefab);
        mount.Body = FindRenderer(mount.Root, BodyName(gender));
        mount.Eyes = FindRenderer(mount.Root, "Eyes");
        mount.Brows = FindRenderer(mount.Root, "Eyebrows");
        WearHead(mount.Body, head);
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

    private static Transform Spawn(Transform parent, GameObject prefab)
    {
        var instance = Object.Instantiate(prefab, parent, false);
        instance.name = "ModularBody";
        instance.transform.localPosition = new Vector3(0f, -0.9f, 0f);
        instance.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        instance.transform.localScale = Vector3.one;
        CharacterClipPose.Prepare(instance);
        return instance.transform;
    }

    private static Renderer FindRenderer(Transform root, string name)
    {
        var found = ModularBoneMap.Find(root, name);
        return found != null ? found.GetComponent<Renderer>() : null;
    }

    private static void WearHead(Renderer body, Mesh head)
    {
        var skin = body as SkinnedMeshRenderer;
        if (skin != null && head != null)
        {
            skin.sharedMesh = head;
        }
    }

    private static string BodyName(byte gender)
    {
        return gender == 1 ? "Superhero_Female" : "SuperHero_Male";
    }
}
