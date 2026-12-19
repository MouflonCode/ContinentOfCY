using UnityEngine;

public sealed class CombatProjectile : MonoBehaviour
{
    private Transform _target;
    private Vector3 _from;
    private float _elapsed;
    private float _duration;
    private bool _flying;

    public bool Flying => _flying;

    public void Launch(Vector3 from, Transform target, float duration)
    {
        _from = from;
        _target = target;
        _duration = duration < 0.05f ? 0.05f : duration;
        _elapsed = 0f;
        _flying = true;
        transform.position = from;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        if (!_flying)
        {
            return;
        }

        _elapsed += Time.deltaTime;
        var t = Mathf.Clamp01(_elapsed / _duration);
        var to = _target != null ? _target.position + Vector3.up * 0.6f : transform.position;
        transform.position = Vector3.Lerp(_from, to, t);
        Face(to - transform.position);
        if (t < 1f)
        {
            return;
        }

        _flying = false;
        gameObject.SetActive(false);
    }

    private void Face(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f)
        {
            return;
        }

        transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
    }
}
