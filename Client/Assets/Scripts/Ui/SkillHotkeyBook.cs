using ContinentOfCY.Shared.Combat;
using UnityEngine;

public sealed class SkillHotkeyBook
{
    public const int Unbound = -1;
    private const string ReadyPref = "cy.skill.hotkeys.ready";
    private readonly int[] _digits = new int[CharacterSkills.Bar.Length];

    public void Load()
    {
        if (PlayerPrefs.GetInt(ReadyPref, 0) == 0)
        {
            ApplyDefaults();
            Save();
            return;
        }

        ReadSaved();
    }

    public int DigitFor(int skillId)
    {
        var index = SkillIndex(skillId);
        return index < 0 ? Unbound : _digits[index];
    }

    public int SkillFor(int digit)
    {
        if (!IsDigit(digit))
        {
            return 0;
        }

        var index = IndexOfDigit(digit);
        return index < 0 ? 0 : CharacterSkills.Bar[index];
    }

    public void Assign(int skillId, int digit)
    {
        var index = SkillIndex(skillId);
        if (index < 0 || !IsDigit(digit))
        {
            return;
        }

        ClearDigit(digit);
        _digits[index] = digit;
        Save();
    }

    private void ApplyDefaults()
    {
        for (var i = 0; i < _digits.Length; i++)
        {
            _digits[i] = i < 9 ? i + 1 : Unbound;
        }
    }

    private void ReadSaved()
    {
        for (var i = 0; i < _digits.Length; i++)
        {
            _digits[i] = ClampDigit(PlayerPrefs.GetInt(Pref(i), Unbound));
        }
    }

    private void ClearDigit(int digit)
    {
        var index = IndexOfDigit(digit);
        if (index >= 0)
        {
            _digits[index] = Unbound;
        }
    }

    private int IndexOfDigit(int digit)
    {
        for (var i = 0; i < _digits.Length; i++)
        {
            if (_digits[i] == digit)
            {
                return i;
            }
        }

        return -1;
    }

    private void Save()
    {
        PlayerPrefs.SetInt(ReadyPref, 1);
        for (var i = 0; i < _digits.Length; i++)
        {
            PlayerPrefs.SetInt(Pref(i), _digits[i]);
        }
    }

    private static int SkillIndex(int skillId)
    {
        return System.Array.IndexOf(CharacterSkills.Bar, skillId);
    }

    private static int ClampDigit(int digit)
    {
        return IsDigit(digit) ? digit : Unbound;
    }

    private static bool IsDigit(int digit)
    {
        return digit >= 0 && digit <= 9;
    }

    private static string Pref(int index)
    {
        return "cy.skill.hotkey." + index;
    }
}
