public static class HudChatGate
{
    private static bool _focused;

    public static bool Focused()
    {
        return _focused;
    }

    public static void SetFocused(bool focused)
    {
        _focused = focused;
    }

    public static void ClearFocus()
    {
        _focused = false;
    }
}
