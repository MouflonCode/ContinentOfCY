using System;
using ContinentOfCY.Shared.Combat;
using UnityEngine.UIElements;

public sealed class HudSkillBarBinder
{
    public event Action<int> SkillChosen;
    public event Action<byte> StanceChosen;
    private readonly Button[] _skills = new Button[4];
    private readonly Label[] _hotkeys = new Label[4];
    private readonly Button _unarmed;
    private readonly Button _melee;
    private readonly Button _bow;
    private SkillHotkeyBook _book;
    private int _selected = CharacterSkills.DefaultSelected();
    private byte _stance = WeaponStance.Unarmed;
    private int _hovered;

    public int SelectedSkillId => _selected;
    public byte Stance => _stance;
    public int HoveredSkillId => _hovered;

    public HudSkillBarBinder(VisualElement root)
    {
        _skills[0] = root.Q<Button>("skill-0");
        _skills[1] = root.Q<Button>("skill-1");
        _skills[2] = root.Q<Button>("skill-2");
        _skills[3] = root.Q<Button>("skill-3");
        _hotkeys[0] = root.Q<Label>("skill-0-hotkey");
        _hotkeys[1] = root.Q<Label>("skill-1-hotkey");
        _hotkeys[2] = root.Q<Label>("skill-2-hotkey");
        _hotkeys[3] = root.Q<Label>("skill-3-hotkey");
        _unarmed = root.Q<Button>("stance-unarmed");
        _melee = root.Q<Button>("stance-melee");
        _bow = root.Q<Button>("stance-bow");
        BindSkills();
        BindStances();
        Paint();
    }

    public void BindHotkeys(SkillHotkeyBook book)
    {
        _book = book;
        PaintHotkeys();
    }

    public void ChooseSkill(int skillId)
    {
        _selected = skillId;
        Paint();
        SkillChosen?.Invoke(skillId);
    }

    public void ChooseStance(byte stance)
    {
        _stance = stance;
        Paint();
        StanceChosen?.Invoke(stance);
    }

    private void BindSkills()
    {
        for (var i = 0; i < CharacterSkills.Bar.Length && i < _skills.Length; i++)
        {
            BindSkill(i, CharacterSkills.Bar[i]);
        }
    }

    private void BindSkill(int index, int skillId)
    {
        var button = _skills[index];
        if (button == null)
        {
            return;
        }

        HudSkillIcons.Apply(button.Q("skill-" + index + "-icon"), skillId);
        button.tooltip = SkillName(skillId);
        button.clicked += () => ChooseSkill(skillId);
        button.RegisterCallback<PointerEnterEvent>(_ => _hovered = skillId);
        button.RegisterCallback<PointerLeaveEvent>(_ => ClearHover(skillId));
    }

    private void ClearHover(int skillId)
    {
        if (_hovered == skillId)
        {
            _hovered = 0;
        }
    }

    private void BindStances()
    {
        BindStance(_unarmed, WeaponStance.Unarmed);
        BindStance(_melee, WeaponStance.Melee);
        BindStance(_bow, WeaponStance.Bow);
    }

    private void BindStance(Button button, byte stance)
    {
        if (button != null)
        {
            button.clicked += () => ChooseStance(stance);
        }
    }

    private void Paint()
    {
        PaintSkills();
        PaintHotkeys();
        PaintStance(_unarmed, WeaponStance.Unarmed);
        PaintStance(_melee, WeaponStance.Melee);
        PaintStance(_bow, WeaponStance.Bow);
    }

    private void PaintSkills()
    {
        for (var i = 0; i < CharacterSkills.Bar.Length && i < _skills.Length; i++)
        {
            PaintSkill(_skills[i], CharacterSkills.Bar[i]);
        }
    }

    private void PaintSkill(Button button, int skillId)
    {
        if (button == null)
        {
            return;
        }

        button.EnableInClassList("selected", skillId == _selected);
    }

    public void PaintHotkeys()
    {
        for (var i = 0; i < CharacterSkills.Bar.Length && i < _hotkeys.Length; i++)
        {
            PaintHotkey(_hotkeys[i], CharacterSkills.Bar[i]);
        }
    }

    private void PaintHotkey(Label label, int skillId)
    {
        if (label == null)
        {
            return;
        }

        label.text = HotkeyText(skillId);
    }

    private string HotkeyText(int skillId)
    {
        if (_book == null)
        {
            return string.Empty;
        }

        var digit = _book.DigitFor(skillId);
        return digit == SkillHotkeyBook.Unbound ? string.Empty : digit.ToString();
    }

    private void PaintStance(Button button, byte stance)
    {
        if (button != null)
        {
            button.EnableInClassList("selected", _stance == stance);
        }
    }

    private static string SkillName(int skillId)
    {
        return SkillCatalog.TryGet(skillId, out var skill) ? skill.Name : "Skill";
    }
}
