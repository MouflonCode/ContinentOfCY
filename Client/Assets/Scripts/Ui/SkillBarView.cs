using System;
using ContinentOfCY.Shared.Combat;

public sealed class SkillBarView
{
    public event Action<int> SkillChosen;
    public event Action<byte> StanceChosen;
    private readonly SkillHotkeyBook _hotkeys = new SkillHotkeyBook();
    private HudSkillBarBinder _bar;
    public int SelectedSkillId { get; private set; } = CharacterSkills.DefaultSelected();
    public byte Stance { get; private set; } = WeaponStance.Unarmed;
    public int HoveredSkillId => _bar != null ? _bar.HoveredSkillId : 0;

    public void Bind(HudSkillBarBinder bar)
    {
        if (bar == null)
        {
            return;
        }

        _hotkeys.Load();
        _bar = bar;
        bar.SkillChosen += OnSkill;
        bar.StanceChosen += OnStance;
        bar.BindHotkeys(_hotkeys);
        SelectedSkillId = bar.SelectedSkillId;
        Stance = bar.Stance;
    }

    public int SkillIdForHotkey(int digit)
    {
        return _hotkeys.SkillFor(digit);
    }

    public void AssignHoveredHotkey(int digit)
    {
        if (HoveredSkillId == 0)
        {
            return;
        }

        _hotkeys.Assign(HoveredSkillId, digit);
        _bar?.PaintHotkeys();
    }

    public void SelectSkill(int skillId)
    {
        _bar?.ChooseSkill(skillId);
    }

    public void ShowStance(byte stance)
    {
        Stance = stance;
        _bar?.ShowStance(stance);
    }

    private void OnSkill(int skillId)
    {
        SelectedSkillId = skillId;
        SkillChosen?.Invoke(skillId);
    }

    private void OnStance(byte stance)
    {
        Stance = stance;
        StanceChosen?.Invoke(stance);
    }
}
