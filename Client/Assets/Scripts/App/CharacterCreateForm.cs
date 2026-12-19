using System;
using ContinentOfCY.Shared.Messages;
using UnityEngine;

public sealed class CharacterCreateForm
{
    public event Action<CreateCharacterRequest> CreateRequested;
    public event Action<CharacterAppearanceData> AppearanceChanged;
    public string Name = "Hero";
    public CharacterAppearanceData Appearance;
    private AppearanceCatalogSO _catalog;

    public void Draw(GuiOrigin origin)
    {
        Name = GUI.TextField(new Rect(origin.X, origin.Y, 300, 24), Name);
        DrawGender(origin.Down(30));
        DrawChips(origin.Down(60));
        if (GUI.Button(new Rect(origin.X, origin.Y + 160, 300, 28), "Create Character"))
        {
            CreateRequested?.Invoke(BuildRequest());
        }
    }

    public void SetAppearance(CharacterAppearanceData data)
    {
        Appearance = data;
        AppearanceChanged?.Invoke(Appearance);
    }

    private void DrawGender(GuiOrigin origin)
    {
        var gender = GUI.Toolbar(new Rect(origin.X, origin.Y, 300, 24), Appearance.Gender, new[] { "Male", "Female" });
        if (gender == Appearance.Gender)
        {
            return;
        }

        Appearance.Gender = (byte)gender;
        AppearanceChanged?.Invoke(Appearance);
    }

    private void DrawChips(GuiOrigin origin)
    {
        var catalog = Catalog();
        var pick = new ChipPick();
        pick.Skin = AppearanceChipRow.Draw(SkinQuery(origin, catalog));
        pick.Eyes = AppearanceChipRow.Draw(EyeQuery(origin.Down(28), catalog));
        pick.Hair = AppearanceChipRow.Draw(HairQuery(origin.Down(56), catalog));
        ApplyChipChanges(pick);
    }

    private AppearanceChipQuery SkinQuery(GuiOrigin origin, AppearanceCatalogSO catalog)
    {
        var query = BaseQuery(origin, "Skin", Appearance.Skin);
        query.Names = catalog.SkinNames;
        query.Colors = catalog.SkinSwatches;
        return query;
    }

    private AppearanceChipQuery EyeQuery(GuiOrigin origin, AppearanceCatalogSO catalog)
    {
        var query = BaseQuery(origin, "Eyes", Appearance.EyeColor);
        query.Names = catalog.EyeNames;
        query.Colors = catalog.EyeSwatches;
        return query;
    }

    private AppearanceChipQuery HairQuery(GuiOrigin origin, AppearanceCatalogSO catalog)
    {
        var query = BaseQuery(origin, "Hair", Appearance.HairColor);
        query.Names = catalog.HairNames;
        query.Colors = catalog.HairSwatches;
        return query;
    }

    private static AppearanceChipQuery BaseQuery(GuiOrigin origin, string label, int selected)
    {
        var query = new AppearanceChipQuery();
        query.X = origin.X;
        query.Y = origin.Y;
        query.Label = label;
        query.Selected = selected;
        return query;
    }

    private void ApplyChipChanges(ChipPick pick)
    {
        if (!ChipChanged(pick))
        {
            return;
        }

        Appearance.Skin = (byte)pick.Skin;
        Appearance.EyeColor = (byte)pick.Eyes;
        Appearance.HairColor = (byte)pick.Hair;
        AppearanceChanged?.Invoke(Appearance);
    }

    private bool ChipChanged(ChipPick pick)
    {
        return pick.Skin != Appearance.Skin || pick.Eyes != Appearance.EyeColor || pick.Hair != Appearance.HairColor;
    }

    private AppearanceCatalogSO Catalog()
    {
        if (_catalog == null)
        {
            _catalog = AppearanceCatalogSO.LoadOrCreate();
        }

        return _catalog;
    }

    private CreateCharacterRequest BuildRequest()
    {
        return new CreateCharacterRequest
        {
            Name = Name,
            Gender = Appearance.Gender,
            Skin = Appearance.Skin,
            EyeColor = Appearance.EyeColor,
            HairColor = Appearance.HairColor
        };
    }
}
