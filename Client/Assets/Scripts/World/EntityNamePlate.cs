using UnityEngine;

public sealed class EntityNamePlate : MonoBehaviour
{
    private const float BarOffset = 1.48f;
    private const float HeadOffset = 1.22f;

    private Transform _root;
    private NamePlateVisual _visual;
    private string _name = string.Empty;
    private int _entityId;
    private bool _alwaysVisible;
    private bool _alive = true;
    private bool _aboveHealthBar;

    public int EntityId => _entityId;
    public bool AlwaysVisible => _alwaysVisible;
    public bool Alive => _alive;

    public void Bind(int entityId, string name, bool alwaysVisible, bool aboveHealthBar)
    {
        _entityId = entityId;
        _name = name;
        _alwaysVisible = alwaysVisible;
        _aboveHealthBar = aboveHealthBar;
        NamePlateSettings.Load();
        EnsureVisuals();
        Restyle();
        SetShown(alwaysVisible);
    }

    public void SetAlive(bool alive)
    {
        _alive = alive;
        if (!alive)
        {
            SetShown(false);
        }
    }

    public void SetShown(bool shown)
    {
        EnsureRoot();
        _root.gameObject.SetActive(shown && _alive);
    }

    private void OnEnable()
    {
        NamePlateSettings.Changed += Restyle;
        if (!string.IsNullOrEmpty(_name))
        {
            Restyle();
        }
    }

    private void OnDisable()
    {
        NamePlateSettings.Changed -= Restyle;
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
        EnsureRoot();
        if (_visual != null)
        {
            return;
        }

        _visual = new NamePlateVisual(_root);
    }

    private void EnsureRoot()
    {
        if (_root != null)
        {
            return;
        }

        _root = FindOrCreateRoot();
        _root.localPosition = new Vector3(0f, _aboveHealthBar ? BarOffset : HeadOffset, 0f);
    }

    private Transform FindOrCreateRoot()
    {
        var existing = transform.Find("NamePlate");
        if (existing != null)
        {
            return existing;
        }

        var created = new GameObject("NamePlate").transform;
        created.SetParent(transform, false);
        return created;
    }

    private void Restyle()
    {
        EnsureVisuals();
        _visual.Rebuild(_name, _alwaysVisible);
    }
}
