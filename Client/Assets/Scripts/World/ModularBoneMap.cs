using System.Collections.Generic;
using UnityEngine;

public static class ModularBoneMap
{
    public static Transform[] Remap(Transform[] source, Transform bodyRoot)
    {
        var bones = Index(bodyRoot);
        var remapped = new Transform[source.Length];
        for (var i = 0; i < source.Length; i++)
        {
            remapped[i] = Match(source[i], bones);
        }

        return remapped;
    }

    public static Transform Find(Transform root, string name)
    {
        if (root.name == name)
        {
            return root;
        }

        for (var i = 0; i < root.childCount; i++)
        {
            var found = Find(root.GetChild(i), name);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }

    private static Dictionary<string, Transform> Index(Transform root)
    {
        var bones = new Dictionary<string, Transform>();
        var all = root.GetComponentsInChildren<Transform>(true);
        for (var i = 0; i < all.Length; i++)
        {
            bones[all[i].name] = all[i];
        }

        return bones;
    }

    private static Transform Match(Transform source, Dictionary<string, Transform> bones)
    {
        if (source != null && bones.TryGetValue(source.name, out var bone))
        {
            return bone;
        }

        return source;
    }
}
