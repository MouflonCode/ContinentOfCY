using ContinentOfCY.Shared.World;
using UnityEngine;

public sealed class CharacterLocomotion : MonoBehaviour
{
    private readonly CharacterClipSampler _sampler = new CharacterClipSampler();
    private readonly PlayerGaitClock _gait = new PlayerGaitClock();
    private ModularAppearanceCatalogSO _catalog;
    private EntityMotion _motion;
    private EntityPresence _presence;

    public void Bind()
    {
        _catalog = ModularAppearanceCatalogSO.Load();
        _motion = GetComponentInParent<EntityMotion>();
        _presence = GetComponentInParent<EntityPresence>();
        Play(IdleClip());
    }

    private void LateUpdate()
    {
        if (!Alive())
        {
            _gait.Rest();
            return;
        }

        Play(NextClip());
        _sampler.Tick();
    }

    private AnimationClip NextClip()
    {
        if (!Traveling())
        {
            _gait.Rest();
            return IdleClip();
        }

        var position = RootPosition();
        _gait.Advance(position.x, position.z, Time.deltaTime);
        return _gait.Running(position.x, position.z) ? RunClip() : WalkClip();
    }

    private void Play(AnimationClip clip)
    {
        _sampler.Bind(transform, clip);
    }

    private bool Traveling()
    {
        return _motion != null && _motion.Traveling;
    }

    private bool Alive()
    {
        return _presence == null || _presence.Alive;
    }

    private Vector3 RootPosition()
    {
        return _motion != null ? _motion.transform.position : transform.position;
    }

    private AnimationClip IdleClip()
    {
        return _catalog != null ? _catalog.Idle : null;
    }

    private AnimationClip WalkClip()
    {
        return ClipOrIdle(_catalog != null ? _catalog.Walk : null);
    }

    private AnimationClip RunClip()
    {
        return ClipOrIdle(_catalog != null ? _catalog.Run : null);
    }

    private AnimationClip ClipOrIdle(AnimationClip clip)
    {
        return clip != null ? clip : IdleClip();
    }
}
