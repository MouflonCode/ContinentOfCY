using UnityEngine;

public static class GroundMarks
{
    private const float MapBound = 100f;
    private const float GridStep = 10f;
    private const float LineWidth = 0.18f;
    private const float LineHeight = 0.04f;
    private static readonly Color LineColor = new Color(0.22f, 0.28f, 0.18f);
    private static readonly Color OriginColor = new Color(0.85f, 0.75f, 0.25f);
    private static readonly Color AxisColor = new Color(0.55f, 0.62f, 0.38f);

    public static void Create()
    {
        var root = new GameObject("GroundMarks");
        CreateGrid(root.transform);
        CreatePost(root.transform, Vector3.zero, 2.4f, OriginColor);
        CreatePost(root.transform, new Vector3(50f, 0f, 0f), 1.6f, AxisColor);
        CreatePost(root.transform, new Vector3(-50f, 0f, 0f), 1.6f, AxisColor);
        CreatePost(root.transform, new Vector3(0f, 0f, 50f), 1.6f, AxisColor);
        CreatePost(root.transform, new Vector3(0f, 0f, -50f), 1.6f, AxisColor);
    }

    private static void CreateGrid(Transform root)
    {
        for (var axis = -MapBound; axis <= MapBound; axis += GridStep)
        {
            CreateLine(root, new Vector3(axis, LineHeight * 0.5f, 0f), new Vector3(LineWidth, LineHeight, MapBound * 2f));
            CreateLine(root, new Vector3(0f, LineHeight * 0.5f, axis), new Vector3(MapBound * 2f, LineHeight, LineWidth));
        }
    }

    private static void CreateLine(Transform root, Vector3 position, Vector3 scale)
    {
        var line = GameObject.CreatePrimitive(PrimitiveType.Cube);
        line.name = "GroundLine";
        line.transform.SetParent(root, false);
        line.transform.position = position;
        line.transform.localScale = scale;
        StripCollider(line);
        PlaceholderLook.Apply(line, LineColor);
    }

    private static void CreatePost(Transform root, Vector3 ground, float height, Color color)
    {
        var post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        post.name = "GroundPost";
        post.transform.SetParent(root, false);
        post.transform.position = new Vector3(ground.x, height * 0.5f, ground.z);
        post.transform.localScale = new Vector3(0.7f, height * 0.5f, 0.7f);
        StripCollider(post);
        PlaceholderLook.Apply(post, color);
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
