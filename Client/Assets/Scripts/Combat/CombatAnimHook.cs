using UnityEngine;

public sealed class CombatAnimHook
{
    public string LastKey { get; private set; } = string.Empty;

    public void Play(Transform visual, string animationKey)
    {
        if (visual == null || string.IsNullOrEmpty(animationKey))
        {
            return;
        }

        LastKey = animationKey;
        var player = visual.GetComponent<ICharacterAnimPlayer>();
        if (player != null)
        {
            player.Play(animationKey);
            return;
        }

        PlayPulse(visual, animationKey);
    }

    private static void PlayPulse(Transform visual, string animationKey)
    {
        var pulse = visual.GetComponent<CombatPulse>();
        if (pulse == null)
        {
            pulse = visual.gameObject.AddComponent<CombatPulse>();
        }

        pulse.Play(animationKey);
    }
}
