using UnityEngine;

public sealed class CombatAnimHook
{
    public void Play(Transform body, string animationKey)
    {
        if (body == null || string.IsNullOrEmpty(animationKey))
        {
            return;
        }

        var pulse = body.GetComponent<CombatPulse>();
        if (pulse == null)
        {
            pulse = body.gameObject.AddComponent<CombatPulse>();
        }

        pulse.Play();
    }
}
