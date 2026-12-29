using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public static class InventoryModelBind
{
    public const string ClassName = "item-model";

    public static Image Make(int instanceId, string className)
    {
        var image = new Image();
        image.AddToClassList(className);
        image.AddToClassList(ClassName);
        image.pickingMode = PickingMode.Ignore;
        image.userData = instanceId;
        image.scaleMode = ScaleMode.ScaleToFit;
        return image;
    }

    public static void Apply(VisualElement root, RenderTexture atlas, Dictionary<int, int> slots)
    {
        if (root == null || atlas == null)
        {
            return;
        }

        root.Query(className: ClassName).ForEach(element => Bind(element, atlas, slots));
    }

    private static void Bind(VisualElement element, RenderTexture atlas, Dictionary<int, int> slots)
    {
        var image = element as Image;
        if (image == null || !(image.userData is int instanceId))
        {
            return;
        }

        if (!slots.TryGetValue(instanceId, out var slot))
        {
            image.image = null;
            return;
        }

        image.image = atlas;
        image.uv = InventoryModelAtlas.Uv(slot);
    }
}
