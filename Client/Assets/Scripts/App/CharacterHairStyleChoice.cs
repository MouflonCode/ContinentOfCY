using System.Collections.Generic;
using ContinentOfCY.Shared.Appearance;

public sealed class CharacterHairStyleChoice
{
    public string[] Labels = new string[0];
    public byte[] Styles = new byte[0];
    public int Selected;

    public static CharacterHairStyleChoice For(CharacterAppearanceData data, string[] names)
    {
        var choice = new CharacterHairStyleChoice();
        choice.Fill(data, names);
        return choice;
    }

    public byte StyleAt(int pick)
    {
        if (pick < 0 || pick >= Styles.Length)
        {
            return 0;
        }

        return Styles[pick];
    }

    private void Fill(CharacterAppearanceData data, string[] names)
    {
        var styles = new List<byte>();
        var labels = new List<string>();
        Collect(data, names, styles, labels);
        Styles = styles.ToArray();
        Labels = labels.ToArray();
        Selected = SelectedIndex(data.HairStyle);
    }

    private static void Collect(CharacterAppearanceData data, string[] names, List<byte> styles, List<string> labels)
    {
        for (byte style = 0; style <= AppearanceLimits.MaxHairStyle; style++)
        {
            if (!AppearanceHairStyles.Allowed(data.Gender, style))
            {
                continue;
            }

            styles.Add(style);
            labels.Add(Label(names, style));
        }
    }

    private static string Label(string[] names, byte style)
    {
        if (names == null || style >= names.Length)
        {
            return style.ToString();
        }

        return names[style];
    }

    private int SelectedIndex(byte style)
    {
        for (var i = 0; i < Styles.Length; i++)
        {
            if (Styles[i] == style)
            {
                return i;
            }
        }

        return 0;
    }
}
