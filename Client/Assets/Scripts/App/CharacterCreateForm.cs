using System;
using ContinentOfCY.Shared.Appearance;
using ContinentOfCY.Shared.Messages;
using UnityEngine;

public sealed class CharacterCreateForm
{
    private const int FormWidth = 360;

    public event Action<CreateCharacterRequest> CreateRequested;
    public event Action<CharacterAppearanceData> AppearanceChanged;
    public string Name = "Hero";
    public CharacterAppearanceData Appearance;
    private AppearanceCatalogSO _catalog;

    public void Draw(GuiOrigin origin)
    {
        Name = GUI.TextField(new Rect(origin.X, origin.Y, FormWidth, 24), Name);
        DrawGender(origin.Down(30));
        var y = DrawChips(origin.Down(60));
        DrawHairStyle(new GuiOrigin(origin.X, y));
        if (GUI.Button(new Rect(origin.X, y + 32, FormWidth, 28), "Create Character"))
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
        var gender = GUI.Toolbar(new Rect(origin.X, origin.Y, FormWidth, 24), Appearance.Gender, new[] { "Male", "Female" });
        if (gender == Appearance.Gender)
        {
            return;
        }

        Appearance.Gender = (byte)gender;
        Appearance.HairStyle = AppearanceHairStyles.Clamp(Appearance.Gender, Appearance.HairStyle);
        AppearanceChanged?.Invoke(Appearance);
    }

    private int DrawChips(GuiOrigin origin)
    {
        var catalog = Catalog();
        var pick = new ChipPick();
        var cursor = origin;
        pick.Skin = DrawSkin(catalog, cursor);
        cursor = cursor.Down(SkinHeight(catalog));
        pick.Eyes = DrawSwatches(EyeQuery(catalog, cursor));
        cursor = cursor.Down(AppearanceChipRow.Height(catalog.EyeNames.Length, FormWidth));
        pick.Hair = DrawSwatches(HairQuery(catalog, cursor));
        cursor = cursor.Down(AppearanceChipRow.Height(catalog.HairNames.Length, FormWidth));
        ApplyChipChanges(pick);
        return cursor.Y;
    }

    private int DrawSkin(AppearanceCatalogSO catalog, GuiOrigin origin)
    {
        var depth = DrawSwatches(DepthQuery(catalog, origin));
        var toneOrigin = origin.Down(AppearanceChipRow.Height(catalog.SkinDepthNames.Length, FormWidth));
        var tone = DrawSwatches(ToneQuery(toneOrigin, depth));
        return SkinPalette.Pack(depth, tone);
    }

    private static int SkinHeight(AppearanceCatalogSO catalog)
    {
        return AppearanceChipRow.Height(catalog.SkinDepthNames.Length, FormWidth)
            + AppearanceChipRow.Height(SkinPalette.UndertoneCount, FormWidth);
    }

    private AppearanceChipQuery DepthQuery(AppearanceCatalogSO catalog, GuiOrigin origin)
    {
        var query = BaseQuery(origin, "Skin", SkinPalette.Depth(Appearance.Skin));
        return NamedQuery(catalog.SkinDepthNames, catalog.SkinDepthSwatches, query);
    }

    private AppearanceChipQuery ToneQuery(GuiOrigin origin, int depth)
    {
        var query = BaseQuery(origin, "Tone", SkinPalette.Undertone(Appearance.Skin));
        return NamedQuery(SkinPalette.UndertoneNames(depth), SkinPalette.UndertoneSwatches(depth), query);
    }

    private AppearanceChipQuery EyeQuery(AppearanceCatalogSO catalog, GuiOrigin origin)
    {
        return NamedQuery(catalog.EyeNames, catalog.EyeSwatches, BaseQuery(origin, "Eyes", Appearance.EyeColor));
    }

    private AppearanceChipQuery HairQuery(AppearanceCatalogSO catalog, GuiOrigin origin)
    {
        return NamedQuery(catalog.HairNames, catalog.HairSwatches, BaseQuery(origin, "Hair", Appearance.HairColor));
    }

    private static AppearanceChipQuery NamedQuery(string[] names, Color[] colors, AppearanceChipQuery query)
    {
        query.Names = names;
        query.Colors = colors;
        return query;
    }

    private static int DrawSwatches(AppearanceChipQuery query)
    {
        return AppearanceChipRow.Draw(query);
    }

    private void DrawHairStyle(GuiOrigin origin)
    {
        var style = CharacterHairStyleBar.Draw(origin, FormWidth, Appearance, Catalog().HairStyleNames);
        if (style == Appearance.HairStyle)
        {
            return;
        }

        Appearance.HairStyle = style;
        AppearanceChanged?.Invoke(Appearance);
    }

    private static AppearanceChipQuery BaseQuery(GuiOrigin origin, string label, int selected)
    {
        var query = new AppearanceChipQuery();
        query.X = origin.X;
        query.Y = origin.Y;
        query.Width = FormWidth;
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
            HairColor = Appearance.HairColor,
            HairStyle = Appearance.HairStyle
        };
    }
}
