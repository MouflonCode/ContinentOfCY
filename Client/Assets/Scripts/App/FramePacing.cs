using UnityEngine;

public static class FramePacing
{
    public static void Apply()
    {
        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = 60;
    }
}
