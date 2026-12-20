using ContinentOfCY.Shared.World;
using UnityEngine;

public static class PlaceholderTown
{
    private const float PadHeight = 0.02f;
    private const float BorderWidth = 0.4f;
    private const float BorderHeight = 0.08f;
    private static readonly Color PadColor = new Color(0.46f, 0.52f, 0.38f, 0.45f);
    private static readonly Color BorderColor = new Color(0.78f, 0.66f, 0.28f);

    public static void Create()
    {
        var root = new GameObject("PlaceholderTown");
        CreatePad(root.transform);
        CreateBorders(root.transform);
    }

    private static void CreatePad(Transform root)
    {
        var pad = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pad.name = "TownPad";
        pad.transform.SetParent(root, false);
        pad.transform.position = new Vector3(0f, PadHeight * 0.5f, 0f);
        pad.transform.localScale = new Vector3(TownBounds.Size, PadHeight, TownBounds.Size);
        StripCollider(pad);
        PlaceholderLook.ApplyTransparent(pad, PadColor);
    }

    private static void CreateBorders(Transform root)
    {
        var half = TownBounds.Size * 0.5f;
        var length = TownBounds.Size + BorderWidth;
        CreateBorder(root, new Vector3(0f, BorderHeight * 0.5f, half), new Vector3(length, BorderHeight, BorderWidth));
        CreateBorder(root, new Vector3(0f, BorderHeight * 0.5f, -half), new Vector3(length, BorderHeight, BorderWidth));
        CreateBorder(root, new Vector3(half, BorderHeight * 0.5f, 0f), new Vector3(BorderWidth, BorderHeight, length));
        CreateBorder(root, new Vector3(-half, BorderHeight * 0.5f, 0f), new Vector3(BorderWidth, BorderHeight, length));
    }

    private static void CreateBorder(Transform root, Vector3 position, Vector3 scale)
    {
        var border = GameObject.CreatePrimitive(PrimitiveType.Cube);
        border.name = "TownBorder";
        border.transform.SetParent(root, false);
        border.transform.position = position;
        border.transform.localScale = scale;
        StripCollider(border);
        PlaceholderLook.Apply(border, BorderColor);
    }

    private static void StripCollider(GameObject body)
    {
        var collider = body.GetComponent<Collider>();
        if (collider != null)
        {
            Object.Destroy(collider);
        }
    }
}
