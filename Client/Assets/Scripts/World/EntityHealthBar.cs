using UnityEngine;

public sealed class EntityHealthBar : MonoBehaviour
{
    private const float Width = 1.2f;
    private const float Height = 0.12f;
    private const float Depth = 0.08f;
    private const float HeadOffset = 1.2f;
    private static readonly Color BackColor = new Color(0.08f, 0.08f, 0.08f);
    private static readonly Color FillColor = new Color(0.82f, 0.12f, 0.12f);

    private Transform _root;
    private Transform _fill;
    private int _maxHp = 1;

    public void Bind(int hp, int maxHp)
    {
        _maxHp = Mathf.Max(1, maxHp);
        EnsureVisuals();
        SetHp(hp);
    }

    public void SetHp(int hp)
    {
        EnsureVisuals();
        var alive = hp > 0;
        _root.gameObject.SetActive(alive);
        if (!alive)
        {
            return;
        }

        ApplyFill(Mathf.Clamp01(hp / (float)_maxHp));
    }

    private void LateUpdate()
    {
        FaceCamera();
    }

    private void FaceCamera()
    {
        if (_root == null)
        {
            return;
        }

        if (!_root.gameObject.activeSelf)
        {
            return;
        }

        ApplyCameraFacing();
    }

    private void ApplyCameraFacing()
    {
        var camera = Camera.main;
        if (camera == null)
        {
            return;
        }

        _root.rotation = camera.transform.rotation;
    }

    private void EnsureVisuals()
    {
        if (_root != null)
        {
            return;
        }

        _root = new GameObject("HealthBar").transform;
        _root.SetParent(transform, false);
        _root.localPosition = new Vector3(0f, HeadOffset, 0f);
        CreatePart("Back", BackColor, new Vector3(Width, Height, Depth), Vector3.zero);
        _fill = CreatePart("Fill", FillColor, FillScale(Width), FillOffset(Width));
    }

    private Transform CreatePart(string name, Color color, Vector3 scale, Vector3 localPosition)
    {
        var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        StripCollider(part);
        PlaceholderLook.Apply(part, color);
        part.transform.SetParent(_root, false);
        part.transform.localScale = scale;
        part.transform.localPosition = localPosition;
        return part.transform;
    }

    private void ApplyFill(float ratio)
    {
        var width = Width * ratio;
        _fill.localScale = FillScale(width);
        _fill.localPosition = FillOffset(width);
    }

    private static Vector3 FillScale(float width)
    {
        return new Vector3(width, Height * 0.7f, Depth * 1.1f);
    }

    private static Vector3 FillOffset(float width)
    {
        return new Vector3((width - Width) * 0.5f, 0f, -0.01f);
    }

    private static void StripCollider(GameObject part)
    {
        var collider = part.GetComponent<Collider>();
        if (collider != null)
        {
            Destroy(collider);
        }
    }
}
