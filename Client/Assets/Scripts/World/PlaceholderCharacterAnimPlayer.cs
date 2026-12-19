using UnityEngine;

public sealed class PlaceholderCharacterAnimPlayer : MonoBehaviour, ICharacterAnimPlayer
{
    private CharacterAnimCatalogSO _catalog;
    private CombatPulse _pulse;
    public string LastKey { get; private set; } = string.Empty;

    public void Bind(CharacterAnimCatalogSO catalog)
    {
        _catalog = catalog != null ? catalog : CharacterAnimCatalogSO.LoadOrCreate();
        EnsurePulse();
    }

    public void Play(string animationKey)
    {
        LastKey = animationKey ?? string.Empty;
        EnsurePulse();
        if (_catalog != null)
        {
            _catalog.HasClip(LastKey);
        }

        _pulse.Play(LastKey);
    }

    private void EnsurePulse()
    {
        if (_pulse != null)
        {
            return;
        }

        _pulse = GetComponent<CombatPulse>();
        if (_pulse == null)
        {
            _pulse = gameObject.AddComponent<CombatPulse>();
        }
    }
}
