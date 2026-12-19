using UnityEngine;

public sealed class PlaceholderHairWigs
{
    public Transform Root;
    private Transform[] _styles;

    public static PlaceholderHairWigs Build(Transform parent)
    {
        var wigs = new PlaceholderHairWigs();
        wigs.Root = PlaceholderPrimitive.Empty(parent, "Hair");
        wigs._styles = new[]
        {
            BuildCrop(wigs.Root),
            BuildLong(wigs.Root),
            BuildTail(wigs.Root)
        };
        wigs.Show(0);
        return wigs;
    }

    public void Show(byte style)
    {
        var selected = style < _styles.Length ? style : (byte)(_styles.Length - 1);
        for (var i = 0; i < _styles.Length; i++)
        {
            _styles[i].gameObject.SetActive(i == selected);
        }
    }

    public void Tint(Color color)
    {
        TintTree(Root, color);
    }

    private static Transform BuildCrop(Transform parent)
    {
        return CapWig(parent, "Crop", new Vector3(0.55f, 0.28f, 0.55f));
    }

    private static Transform BuildLong(Transform parent)
    {
        var wig = CapWig(parent, "Long", new Vector3(0.56f, 0.24f, 0.56f));
        PlacePart(wig, FallPiece());
        return wig;
    }

    private static Transform BuildTail(Transform parent)
    {
        var wig = CapWig(parent, "Tail", new Vector3(0.52f, 0.22f, 0.52f));
        var tail = PlacePart(wig, TailPiece());
        tail.localRotation = Quaternion.Euler(55f, 0f, 0f);
        return wig;
    }

    private static Transform CapWig(Transform parent, string name, Vector3 capScale)
    {
        var wig = PlaceholderPrimitive.Empty(parent, name);
        PlacePart(wig, CapPiece(capScale));
        return wig;
    }

    private static Transform PlacePart(Transform parent, WigPiece piece)
    {
        return PlaceholderPrimitive.Place(
            PlaceholderPrimitive.Create(parent, piece.Name, piece.Type),
            piece.Local,
            piece.Scale);
    }

    private static WigPiece CapPiece(Vector3 scale)
    {
        return Piece("Cap", PrimitiveType.Sphere, Vector3.zero, scale);
    }

    private static WigPiece FallPiece()
    {
        return Piece("Fall", PrimitiveType.Capsule, new Vector3(0f, -0.32f, -0.10f), new Vector3(0.42f, 0.36f, 0.22f));
    }

    private static WigPiece TailPiece()
    {
        return Piece("Ponytail", PrimitiveType.Capsule, new Vector3(0f, -0.10f, -0.34f), new Vector3(0.16f, 0.28f, 0.16f));
    }

    private static WigPiece Piece(string name, PrimitiveType type, Vector3 local, Vector3 scale)
    {
        return new WigPiece { Name = name, Type = type, Local = local, Scale = scale };
    }

    private static void TintTree(Transform root, Color color)
    {
        var renderer = root.GetComponent<Renderer>();
        if (renderer != null)
        {
            AppearanceTint.Apply(renderer, color);
        }

        for (var i = 0; i < root.childCount; i++)
        {
            TintTree(root.GetChild(i), color);
        }
    }

    private struct WigPiece
    {
        public string Name;
        public PrimitiveType Type;
        public Vector3 Local;
        public Vector3 Scale;
    }
}
