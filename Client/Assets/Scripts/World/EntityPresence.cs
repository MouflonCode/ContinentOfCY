using UnityEngine;

public sealed class EntityPresence : MonoBehaviour
{
    private const float DeathSeconds = 0.8f;
    private const float SpawnSeconds = 0.45f;
    private const float AliveHeight = 1f;
    private const float CorpseHeight = 0.35f;
    private const float SpawnStartHeight = 0.2f;
    private const float SpawnStartScale = 0.2f;
    private static readonly Color CorpseColor = new Color(0.22f, 0.18f, 0.16f);

    private Renderer _renderer;
    private Collider _collider;
    private Color _aliveColor = Color.white;
    private float _elapsed;
    private float _duration;
    private bool _alive = true;
    private bool _animating;
    private Pose _from;
    private Pose _to;

    public bool Alive => _alive;

    public void Bind(int hp, Color aliveColor)
    {
        _aliveColor = aliveColor;
        CacheParts();
        if (hp > 0)
        {
            PlaySpawn();
            return;
        }

        ShowCorpse();
    }

    public void SetHp(int hp)
    {
        if (hp > 0)
        {
            BecomeAlive();
            return;
        }

        BecomeDead();
    }

    private void Update()
    {
        if (!_animating)
        {
            return;
        }

        _elapsed += Time.deltaTime;
        ApplyPose(LerpPose(_from, _to, Progress()));
        if (_elapsed >= _duration)
        {
            FinishAnimation();
        }
    }

    private void BecomeAlive()
    {
        if (_alive)
        {
            return;
        }

        PlaySpawn();
    }

    private void BecomeDead()
    {
        if (!_alive)
        {
            return;
        }

        PlayDeath();
    }

    private void PlaySpawn()
    {
        _alive = true;
        SetTargetable(true);
        BeginAnimation(SpawnStart(), AlivePose(), SpawnSeconds);
    }

    private void PlayDeath()
    {
        _alive = false;
        SetTargetable(false);
        BeginAnimation(CurrentPose(), CorpsePose(), DeathSeconds);
    }

    private void ShowCorpse()
    {
        _alive = false;
        _animating = false;
        SetTargetable(false);
        ApplyPose(CorpsePose());
    }

    private void BeginAnimation(Pose from, Pose to, float duration)
    {
        _from = from;
        _to = to;
        _duration = duration;
        _elapsed = 0f;
        _animating = true;
        ApplyPose(from);
    }

    private void FinishAnimation()
    {
        _animating = false;
        ApplyPose(_to);
    }

    private float Progress()
    {
        if (_duration <= 0f)
        {
            return 1f;
        }

        return Mathf.Clamp01(_elapsed / _duration);
    }

    private Pose CurrentPose()
    {
        return MakePose(transform.position, transform.rotation, transform.localScale, CurrentColor());
    }

    private Pose AlivePose()
    {
        return MakePose(Ground(AliveHeight), Quaternion.identity, Vector3.one, _aliveColor);
    }

    private Pose SpawnStart()
    {
        return MakePose(Ground(SpawnStartHeight), Quaternion.identity, Vector3.one * SpawnStartScale, _aliveColor);
    }

    private Pose CorpsePose()
    {
        var fall = Quaternion.Euler(0f, transform.eulerAngles.y, 90f);
        return MakePose(Ground(CorpseHeight), fall, Vector3.one, CorpseColor);
    }

    private static Pose MakePose(Vector3 position, Quaternion rotation, Vector3 scale, Color color)
    {
        return new Pose
        {
            Position = position,
            Rotation = rotation,
            Scale = scale,
            Color = color
        };
    }

    private void ApplyPose(Pose pose)
    {
        transform.position = pose.Position;
        transform.rotation = pose.Rotation;
        transform.localScale = pose.Scale;
        ApplyColor(pose.Color);
    }

    private void ApplyColor(Color color)
    {
        CacheParts();
        _renderer.material.color = color;
        _renderer.material.SetColor("_BaseColor", color);
    }

    private Color CurrentColor()
    {
        CacheParts();
        return _renderer.material.HasProperty("_BaseColor")
            ? _renderer.material.GetColor("_BaseColor")
            : _renderer.material.color;
    }

    private void SetTargetable(bool targetable)
    {
        CacheParts();
        if (_collider != null)
        {
            _collider.enabled = targetable;
        }

        SetPickable(targetable);
    }

    private void SetPickable(bool targetable)
    {
        var pick = GetComponent<EntityPickVolume>();
        if (pick != null)
        {
            pick.SetTargetable(targetable);
        }
    }

    private void CacheParts()
    {
        if (_renderer == null)
        {
            _renderer = GetComponent<Renderer>();
        }

        if (_collider == null)
        {
            _collider = GetComponent<Collider>();
        }
    }

    private Vector3 Ground(float height)
    {
        return new Vector3(transform.position.x, height, transform.position.z);
    }

    private static Pose LerpPose(Pose from, Pose to, float t)
    {
        return MakePose(
            Vector3.Lerp(from.Position, to.Position, t),
            Quaternion.Slerp(from.Rotation, to.Rotation, t),
            Vector3.Lerp(from.Scale, to.Scale, t),
            Color.Lerp(from.Color, to.Color, t));
    }

    private struct Pose
    {
        public Vector3 Position;
        public Quaternion Rotation;
        public Vector3 Scale;
        public Color Color;
    }
}
