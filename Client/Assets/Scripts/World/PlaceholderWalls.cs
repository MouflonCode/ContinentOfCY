using ContinentOfCY.Shared.Pathing;
using UnityEngine;

public static class PlaceholderWalls
{
    private static readonly Color WallColor = new Color(0.38f, 0.34f, 0.3f);

    public static void Create()
    {
        var root = new GameObject("PlaceholderWalls");
        for (var i = 0; i < ObstacleCatalog.Boxes.Length; i++)
        {
            CreateWall(root.transform, ObstacleCatalog.Boxes[i], i);
        }
    }

    private static void CreateWall(Transform root, ObstacleBox box, int index)
    {
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "Wall";
        wall.transform.SetParent(root, false);
        wall.transform.position = new Vector3(box.CenterX, box.Height * 0.5f, box.CenterZ);
        wall.transform.localScale = new Vector3(box.SizeX, box.Height, box.SizeZ);
        PlaceholderLook.Apply(wall, WallColor);
        wall.AddComponent<PlaceholderWall>().Index = index;
    }
}
