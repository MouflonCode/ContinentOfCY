using UnityEngine;

public struct EyePair
{
    public Color Left;
    public Color Right;

    public static EyePair Same(Color color)
    {
        return new EyePair { Left = color, Right = color };
    }
}
