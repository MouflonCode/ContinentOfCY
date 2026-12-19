using UnityEngine;

public sealed class AnimatorCharacterAnimPlayer : MonoBehaviour, ICharacterAnimPlayer
{
    private CharacterAnimCatalogSO _catalog;
    private Animator _animator;
    private PlaceholderCharacterAnimPlayer _fallback;

    public void Bind(CharacterAnimCatalogSO catalog)
    {
        _catalog = catalog != null ? catalog : CharacterAnimCatalogSO.LoadOrCreate();
        _animator = GetComponent<Animator>();
        _fallback = GetComponent<PlaceholderCharacterAnimPlayer>();
    }

    public void Play(string animationKey)
    {
        if (TryPlayState(animationKey))
        {
            return;
        }

        PlayFallback(animationKey);
    }

    private bool TryPlayState(string animationKey)
    {
        if (!CanPlayState(animationKey, out var stateName))
        {
            return false;
        }

        _animator.Play(stateName);
        return true;
    }

    private bool CanPlayState(string animationKey, out string stateName)
    {
        stateName = string.Empty;
        if (_animator == null || _catalog == null)
        {
            return false;
        }

        return TryStateName(animationKey, out stateName);
    }

    private bool TryStateName(string animationKey, out string stateName)
    {
        stateName = string.Empty;
        if (!_catalog.TryGet(animationKey, out var entry) || string.IsNullOrEmpty(entry.StateName))
        {
            return false;
        }

        stateName = entry.StateName;
        return true;
    }

    private void PlayFallback(string animationKey)
    {
        if (_fallback != null)
        {
            _fallback.Play(animationKey);
        }
    }
}
