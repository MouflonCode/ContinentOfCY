using UnityEngine;

public struct FloatingCombatMotion
{
    public Transform Follow;
    public Vector3 LastAnchor;
    public Vector3 Jitter;
    public Vector3 Velocity;
    public float Age;
    public float Lifetime;
    public DamageStyleSO Style;

    public bool Expired => Age >= Lifetime;

    public float NormalizedAge => Lifetime <= 0f ? 1f : Mathf.Clamp01(Age / Lifetime);

    public static FloatingCombatMotion Spawn(CombatTextRequest request, DamageStyleSO style)
    {
        return new FloatingCombatMotion
        {
            Follow = request.Follow,
            LastAnchor = request.WorldPosition,
            Jitter = RandomJitter(style.SpawnJitter),
            Velocity = Burst(style),
            Age = 0f,
            Lifetime = Mathf.Max(0.05f, style.Lifetime),
            Style = style
        };
    }

    public void Advance(float deltaTime)
    {
        Age += deltaTime;
        LastAnchor = Anchor();
    }

    public Vector3 WorldPosition()
    {
        return Anchor() + Jitter + Arc();
    }

    public float Scale()
    {
        return Style.ScaleCurve.Evaluate(NormalizedAge);
    }

    public float Alpha()
    {
        return Style.AlphaCurve.Evaluate(NormalizedAge);
    }

    private Vector3 Anchor()
    {
        if (Follow == null)
        {
            return LastAnchor;
        }

        return CombatTextHead.Position(Follow);
    }

    private Vector3 Arc()
    {
        return Velocity * Age;
    }

    private static Vector3 Burst(DamageStyleSO style)
    {
        var spread = style.TrajectorySpread;
        return new Vector3(Random.Range(-spread, spread), style.StartSpeed, Random.Range(-spread, spread));
    }

    private static Vector3 RandomJitter(float amount)
    {
        return new Vector3(Random.Range(-amount, amount), Random.Range(0f, amount * 0.35f), Random.Range(-amount, amount));
    }
}
