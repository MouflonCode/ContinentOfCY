using System;

[Flags]
public enum VisualMaskFlags
{
    None = 0,
    HideHair = 1 << 0,
    HideEyes = 1 << 1,
    HideTorso = 1 << 2
}
