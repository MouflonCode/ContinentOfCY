using UnityEngine;

public sealed class NamePlateVisual
{
    private readonly Transform _root;
    private Transform _back;
    private Transform _accent;
    private TextMesh _label;
    private TextMesh _shadow;
    private NamePlateTheme _theme;
    private string _name = string.Empty;
    private bool _alwaysVisible;

    public NamePlateVisual(Transform root)
    {
        _root = root;
    }

    public void Rebuild(string name, bool alwaysVisible)
    {
        _name = name;
        _alwaysVisible = alwaysVisible;
        _theme = NamePlateSettings.Theme;
        Clear();
        CreateLabel();
        CreateShadow();
        CreateBack();
        CreateAccent();
        _root.localScale = Vector3.one * NamePlateSettings.Scale;
    }

    private void CreateLabel()
    {
        _label = CreateText("Label", _theme.TextColor(_alwaysVisible), Vector3.zero);
    }

    private void CreateShadow()
    {
        if (!_theme.ShowShadow)
        {
            return;
        }

        _shadow = CreateText("Shadow", new Color(0f, 0f, 0f, 0.7f), new Vector3(0.015f, -0.015f, 0.01f));
    }

    private void CreateBack()
    {
        if (!_theme.ShowBack)
        {
            return;
        }

        _back = CreatePlate("Back", _theme.BackColor, BackScale(), BackPosition());
    }

    private void CreateAccent()
    {
        if (!_theme.ShowAccent)
        {
            return;
        }

        _accent = CreatePlate("Accent", _theme.AccentColor(_alwaysVisible), AccentScale(), AccentPosition());
    }

    private TextMesh CreateText(string objectName, Color color, Vector3 localPosition)
    {
        var body = new GameObject(objectName);
        body.transform.SetParent(_root, false);
        body.transform.localPosition = localPosition;
        var label = body.AddComponent<TextMesh>();
        ApplyText(label, color);
        return label;
    }

    private void ApplyText(TextMesh label, Color color)
    {
        var font = BuiltinFont();
        label.font = font;
        label.text = _name;
        label.color = color;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.characterSize = _theme.CharacterSize;
        label.fontSize = 64;
        label.fontStyle = FontStyle.Bold;
        AssignFontMaterial(label, font);
    }

    private static void AssignFontMaterial(TextMesh label, Font font)
    {
        if (font == null)
        {
            return;
        }

        label.GetComponent<MeshRenderer>().material = font.material;
    }

    private Transform CreatePlate(string objectName, Color color, Vector3 scale, Vector3 localPosition)
    {
        var plate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        plate.name = objectName;
        StripCollider(plate);
        PlaceholderLook.Apply(plate, color);
        plate.transform.SetParent(_root, false);
        plate.transform.localScale = scale;
        plate.transform.localPosition = localPosition;
        return plate.transform;
    }

    private Vector3 BackScale()
    {
        var size = LabelSize();
        return new Vector3(size.x + 0.22f, size.y + 0.12f, 0.04f);
    }

    private Vector3 AccentScale()
    {
        var size = LabelSize();
        return new Vector3(size.x + 0.22f, 0.035f, 0.045f);
    }

    private Vector3 BackPosition()
    {
        return new Vector3(0f, 0f, 0.03f);
    }

    private Vector3 AccentPosition()
    {
        var size = LabelSize();
        return new Vector3(0f, -(size.y * 0.5f) - 0.04f, 0.02f);
    }

    private Vector3 LabelSize()
    {
        var measured = MeasuredSize();
        if (measured.x > 0.1f)
        {
            return measured;
        }

        return EstimatedSize();
    }

    private Vector3 MeasuredSize()
    {
        if (_label == null)
        {
            return Vector3.zero;
        }

        return _label.GetComponent<Renderer>().localBounds.size;
    }

    private Vector3 EstimatedSize()
    {
        var width = Mathf.Max(0.7f, _name.Length * _theme.CharacterSize * 3.65f);
        var height = _theme.CharacterSize * 7.2f;
        return new Vector3(width, height, 0f);
    }

    private void Clear()
    {
        DestroyChild(_back);
        DestroyChild(_accent);
        DestroyLabel(_label);
        DestroyLabel(_shadow);
        _back = null;
        _accent = null;
        _label = null;
        _shadow = null;
    }

    private static void DestroyChild(Transform child)
    {
        if (child != null)
        {
            Object.Destroy(child.gameObject);
        }
    }

    private static void DestroyLabel(TextMesh label)
    {
        if (label != null)
        {
            Object.Destroy(label.gameObject);
        }
    }

    private static void StripCollider(GameObject part)
    {
        var collider = part.GetComponent<Collider>();
        if (collider != null)
        {
            Object.Destroy(collider);
        }
    }

    private static Font BuiltinFont()
    {
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font != null)
        {
            return font;
        }

        return Resources.GetBuiltinResource<Font>("Arial.ttf");
    }
}
