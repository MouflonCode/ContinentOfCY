using UnityEngine;
using UnityEngine.UIElements;

public sealed class HudUnitFrame
{
    private readonly Label _name;
    private readonly Label _level;
    private readonly VisualElement _portrait;
    private readonly HudMiniBar _health;
    private readonly HudMiniBar _mana;

    public HudUnitFrame(VisualElement root)
    {
        _name = root.Q<Label>("unit-name");
        _level = root.Q<Label>("unit-level");
        _portrait = root.Q("portrait");
        _health = new HudMiniBar(root.Q("unit-health-fill"));
        _mana = new HudMiniBar(root.Q("unit-mana-fill"));
    }

    public void SetIdentity(string name, int level)
    {
        if (_name != null)
        {
            _name.text = string.IsNullOrEmpty(name) ? "Hero" : name;
        }

        SetLevel(level);
    }

    public void SetLevel(int level)
    {
        if (_level != null)
        {
            _level.text = (level < 1 ? 1 : level).ToString();
        }
    }

    public void SetHp(int hp, int maxHp)
    {
        _health.Set(hp, maxHp);
    }

    public void SetMana(int mana, int maxMana)
    {
        _mana.Set(mana, maxMana);
    }

    public void SetPortrait(RenderTexture texture)
    {
        if (_portrait == null || texture == null)
        {
            return;
        }

        _portrait.style.backgroundImage = Background.FromRenderTexture(texture);
        _portrait.MarkDirtyRepaint();
    }
}
