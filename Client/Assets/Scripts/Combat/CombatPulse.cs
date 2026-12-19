using UnityEngine;

public sealed class CombatPulse : MonoBehaviour
{
    private const float Duration = 0.12f;
    private Vector3 _baseScale = Vector3.one;
    private float _until;
    private bool _armed;

    public void Play()
    {
        Play(string.Empty);
    }

    public void Play(string animationKey)
    {
        if (!_armed)
        {
            _baseScale = transform.localScale;
            _armed = true;
        }

        _until = Time.time + Duration;
        transform.localScale = _baseScale * ScaleFor(animationKey);
    }

    private void Update()
    {
        if (!_armed || Time.time < _until)
        {
            return;
        }

        transform.localScale = _baseScale;
    }

    private static float ScaleFor(string animationKey)
    {
        if (animationKey == "skill.beam")
        {
            return 1.12f;
        }

        if (animationKey == "skill.bolt")
        {
            return 1.1f;
        }

        if (animationKey == "attack.bow" || animationKey == "skill.shot")
        {
            return 1.05f;
        }

        return 1.08f;
    }
}
