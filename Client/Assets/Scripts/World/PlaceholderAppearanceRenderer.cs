using UnityEngine;

public sealed class PlaceholderAppearanceRenderer : MonoBehaviour, ICharacterAppearanceRenderer
{
    private AppearanceCatalogSO _catalog;
    private PlaceholderAppearanceParts _parts;
    private CharacterAppearanceData _data;
    private VisualMaskFlags _mask;

    public CharacterAppearanceData Data => _data;

    public void Bind(AppearanceCatalogSO catalog)
    {
        _catalog = catalog != null ? catalog : AppearanceCatalogSO.LoadOrCreate();
        EnsureParts();
    }

    public void ApplyAppearance(CharacterAppearanceData data)
    {
        EnsureParts();
        _data = data;
        _parts.ApplyLook(data);
        Tint();
        _parts.SetVisible(_mask);
    }

    public void SetVisibilityMask(VisualMaskFlags mask)
    {
        EnsureParts();
        _mask = mask;
        _parts.SetVisible(_mask);
    }

    public void RestoreLook()
    {
        ApplyAppearance(_data);
    }

    private void Tint()
    {
        var catalog = Catalog();
        var eyes = catalog.Eyes(_data);
        AppearanceTint.Apply(_parts.Body.GetComponent<Renderer>(), catalog.Skin(_data));
        AppearanceTint.Apply(_parts.LeftEye.GetComponent<Renderer>(), eyes.Left);
        AppearanceTint.Apply(_parts.RightEye.GetComponent<Renderer>(), eyes.Right);
        AppearanceTint.Apply(_parts.LeftPupil.GetComponent<Renderer>(), PlaceholderAppearanceParts.PupilColor);
        AppearanceTint.Apply(_parts.RightPupil.GetComponent<Renderer>(), PlaceholderAppearanceParts.PupilColor);
        _parts.Hair.Tint(catalog.Hair(_data));
    }

    private void EnsureParts()
    {
        if (_parts != null)
        {
            return;
        }

        _parts = PlaceholderAppearanceParts.Build(transform);
    }

    private AppearanceCatalogSO Catalog()
    {
        if (_catalog == null)
        {
            _catalog = AppearanceCatalogSO.LoadOrCreate();
        }

        return _catalog;
    }
}
