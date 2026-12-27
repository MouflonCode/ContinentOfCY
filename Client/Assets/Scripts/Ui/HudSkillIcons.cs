using ContinentOfCY.Shared.Combat;
using UnityEngine;
using UnityEngine.UIElements;

public static class HudSkillIcons
{
    public static void Apply(VisualElement icon, int skillId)
    {
        if (icon == null)
        {
            return;
        }

        var texture = Resources.Load<Texture2D>(PathFor(skillId));
        if (texture != null)
        {
            icon.style.backgroundImage = texture;
        }
    }

    private static string PathFor(int skillId)
    {
        if (skillId == SkillId.DummyShot)
        {
            return "Ui/Art/Icons/Skills/skill_multishot";
        }

        if (skillId == SkillId.DummyBolt)
        {
            return "Ui/Art/Icons/Skills/skill_fireball";
        }

        if (skillId == SkillId.DummyBeam)
        {
            return "Ui/Art/Icons/Skills/skill_lightning";
        }

        return "Ui/Art/Icons/Skills/skill_slash";
    }
}
