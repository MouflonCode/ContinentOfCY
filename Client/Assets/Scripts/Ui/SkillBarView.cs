using System;
using ContinentOfCY.Shared.Combat;
using UnityEngine;

public sealed class SkillBarView
{
    public event Action<int> SkillChosen;
    public event Action<byte> StanceChosen;
    public int SelectedSkillId { get; private set; } = CharacterSkills.DefaultSelected();
    public byte Stance { get; private set; } = WeaponStance.Unarmed;

    public void Draw()
    {
        DrawSkills();
        DrawStances();
    }

    public bool Blocks(Vector2 gui)
    {
        return BarRect().Contains(gui);
    }

    private void DrawSkills()
    {
        GUI.Box(BarRect(), "Skills");
        for (var i = 0; i < CharacterSkills.Bar.Length; i++)
        {
            DrawSkill(i, CharacterSkills.Bar[i]);
        }
    }

    private void DrawSkill(int index, int skillId)
    {
        if (!SkillCatalog.TryGet(skillId, out var skill))
        {
            return;
        }

        var label = skill.Id == SelectedSkillId ? "[" + skill.Name + "]" : skill.Name;
        if (GUI.Button(SkillRect(index), label))
        {
            SelectedSkillId = skill.Id;
            SkillChosen?.Invoke(skill.Id);
        }
    }

    private void DrawStances()
    {
        DrawStance(0, WeaponStance.Unarmed, "Unarmed");
        DrawStance(1, WeaponStance.Melee, "Melee");
        DrawStance(2, WeaponStance.Bow, "Bow");
    }

    private void DrawStance(int index, byte stance, string name)
    {
        var label = Stance == stance ? "[" + name + "]" : name;
        if (!GUI.Button(StanceRect(index), label))
        {
            return;
        }

        Stance = stance;
        StanceChosen?.Invoke(stance);
    }

    public static Rect BarRect()
    {
        return new Rect((Screen.width - 700f) * 0.5f, Screen.height - 118f, 700f, 108f);
    }

    private static Rect SkillRect(int index)
    {
        return new Rect(BarRect().x + 12f + index * 170f, BarRect().y + 24f, 160f, 32f);
    }

    private static Rect StanceRect(int index)
    {
        return new Rect(BarRect().x + 12f + index * 170f, BarRect().y + 64f, 160f, 32f);
    }
}
