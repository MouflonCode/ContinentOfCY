using UnityEngine;

public sealed class CombatPulse : MonoBehaviour
{
    private const float Duration = 0.12f;
    private Vector3 _baseScale = Vector3.one;
    private float _until;
    private bool _armed;

    public void Play()
    {
        if (!_armed)
        {
            _baseScale = transform.localScale;
            _armed = true;
        }

        _until = Time.time + Duration;
        transform.localScale = _baseScale * 1.08f;
    }

    private void Update()
    {
        if (!_armed || Time.time < _until)
        {
            return;
        }

        transform.localScale = _baseScale;
    }
}
