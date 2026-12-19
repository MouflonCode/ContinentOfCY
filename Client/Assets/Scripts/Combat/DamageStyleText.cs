public readonly struct DamageStyleText
{
    public readonly string Prefix;
    public readonly string Suffix;
    public readonly string Label;

    public DamageStyleText(string prefix, string suffix, string label)
    {
        Prefix = prefix;
        Suffix = suffix;
        Label = label;
    }

    public static DamageStyleText Empty => new DamageStyleText(string.Empty, string.Empty, string.Empty);
}
