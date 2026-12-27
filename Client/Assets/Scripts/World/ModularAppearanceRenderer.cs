using UnityEngine;

public sealed class ModularAppearanceRenderer : MonoBehaviour, ICharacterAppearanceRenderer
{
    private AppearanceCatalogSO _look;
    private ModularAppearanceCatalogSO _modular;
    private ModularBodyMount _body;
    private ModularOutfitMount _outfit;
    private ModularHairMount _hair;
    private CharacterAppearanceData _data;
    private VisualMaskFlags _mask;

    public void Bind(AppearanceCatalogSO look, ModularAppearanceCatalogSO modular)
    {
        _look = look != null ? look : AppearanceCatalogSO.LoadOrCreate();
        _modular = modular != null ? modular : ModularAppearanceCatalogSO.Load();
    }

    public void ApplyAppearance(CharacterAppearanceData data)
    {
        _data = data;
        EnsureBody(data.Gender);
        EnsureOutfit(data.Gender);
        EnsureHair(data);
        Tint();
        SetVisibilityMask(_mask);
    }

    public void SetVisibilityMask(VisualMaskFlags mask)
    {
        _mask = mask;
        var showTorso = (mask & VisualMaskFlags.HideTorso) == 0;
        SetShown(_body != null ? _body.Body : null, showTorso);
        SetShown(_body != null ? _body.Eyes : null, (mask & VisualMaskFlags.HideEyes) == 0);
        SetShown(_body != null ? _body.Brows : null, (mask & VisualMaskFlags.HideEyes) == 0);
        if (_outfit != null)
        {
            _outfit.SetVisible(showTorso);
        }

        if (_hair != null)
        {
            _hair.SetVisible((mask & VisualMaskFlags.HideHair) == 0);
        }
    }

    private void EnsureBody(byte gender)
    {
        if (SameBody(gender))
        {
            return;
        }

        ClearHair();
        ClearOutfit();
        ClearBody();
        var head = _modular.HasOutfits() ? _modular.Head(gender) : null;
        _body = ModularBodyMount.Attach(transform, _modular.Body(gender), gender, head);
    }

    private void EnsureOutfit(byte gender)
    {
        if (SameOutfit(gender) || !_modular.HasOutfits())
        {
            return;
        }

        ClearOutfit();
        var body = _body != null ? _body.Root : null;
        _outfit = ModularOutfitMount.Attach(transform, body, _modular.Outfit(gender), gender);
    }

    private void EnsureHair(CharacterAppearanceData data)
    {
        if (SameHair(data))
        {
            return;
        }

        ClearHair();
        var body = _body != null ? _body.Root : null;
        _hair = ModularHairMount.Attach(transform, body, _modular.Hair(data.Gender, data.HairStyle), data);
    }

    private bool SameBody(byte gender)
    {
        return _body != null && BodyAlive() && _body.Gender == gender;
    }

    private bool SameOutfit(byte gender)
    {
        return _outfit != null && OutfitAlive() && _outfit.Gender == gender;
    }

    private bool SameHair(CharacterAppearanceData data)
    {
        return _hair != null && HairAlive() && HairMatches(data);
    }

    private bool BodyAlive()
    {
        return _body.Root != null;
    }

    private bool OutfitAlive()
    {
        return _outfit.Root != null;
    }

    private bool HairAlive()
    {
        return _hair.Root != null;
    }

    private bool HairMatches(CharacterAppearanceData data)
    {
        return _hair.Gender == data.Gender && _hair.Style == data.HairStyle;
    }

    private void ClearBody()
    {
        if (_body == null)
        {
            return;
        }

        _body.Clear();
    }

    private void Tint()
    {
        var look = Look();
        ModularLookTint.Skin(_body.Body, ModularSkinMap.For(_modular, _data.Gender, _data.Skin, look.Skin(_data)));
        ModularLookTint.Eyes(_body.Eyes, ModularEyeMap.For(_body.Eyes, _data.EyeColor, look.Eyes(_data).Left));
        ModularLookTint.Hair(_body.Brows, look.Hair(_data));
        TintOutfit(look);
        if (_hair != null)
        {
            ModularLookTint.Hair(_hair.Hair, look.Hair(_data));
        }
    }

    private void TintOutfit(AppearanceCatalogSO look)
    {
        if (_outfit == null)
        {
            return;
        }

        _outfit.TintSkin(ModularSkinMap.OutfitFor(_modular, _data.Gender, _data.Skin, look.Skin(_data)));
    }

    private void ClearOutfit()
    {
        if (_outfit != null)
        {
            _outfit.Clear();
            _outfit = null;
        }
    }

    private void ClearHair()
    {
        if (_hair != null)
        {
            _hair.Clear();
            _hair = null;
        }
    }

    private AppearanceCatalogSO Look()
    {
        if (_look == null)
        {
            _look = AppearanceCatalogSO.LoadOrCreate();
        }

        return _look;
    }

    private static void SetShown(Renderer renderer, bool visible)
    {
        if (renderer != null)
        {
            renderer.enabled = visible;
        }
    }
}
