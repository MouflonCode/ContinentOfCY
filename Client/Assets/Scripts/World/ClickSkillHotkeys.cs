public sealed class ClickSkillHotkeys
{
    public bool TryAssign(HudView hud)
    {
        if (!Ready(hud))
        {
            return false;
        }

        return AssignPressed(hud);
    }

    public bool TryUse(HudView hud, out int skillId)
    {
        skillId = 0;
        if (!Ready(hud) || HudSkillDigits.CtrlHeld())
        {
            return false;
        }

        return ReadBound(hud, out skillId);
    }

    private static bool AssignPressed(HudView hud)
    {
        if (!HudSkillDigits.CtrlHeld() || !HudSkillDigits.TryPressed(out var digit))
        {
            return false;
        }

        hud.AssignHoveredHotkey(digit);
        return true;
    }

    private static bool ReadBound(HudView hud, out int skillId)
    {
        skillId = 0;
        if (!HudSkillDigits.TryPressed(out var digit))
        {
            return false;
        }

        skillId = hud.SkillIdForHotkey(digit);
        return skillId != 0;
    }

    private static bool Ready(HudView hud)
    {
        return hud != null && !HudChatGate.Focused();
    }
}
