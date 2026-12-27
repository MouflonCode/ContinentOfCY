using UnityEngine.UIElements;

public sealed class GameHudBinder
{
    public readonly HudOrbView Health;
    public readonly HudOrbView Mana;
    public readonly HudExpView Exp;
    public readonly HudUnitFrame Unit;
    public readonly HudSkillBarBinder Skills;
    public readonly HudInventoryView Inventory;
    public readonly VisualElement Root;

    public GameHudBinder(VisualElement root)
    {
        Root = root;
        Health = new HudOrbView(
            root.Q("health-clip"),
            root.Q("health-fill"),
            root.Q("health-surface"),
            root.Q<Label>("health-label"),
            "Ui/Shaders/OrbLiquidHealth");
        Mana = new HudOrbView(
            root.Q("mana-clip"),
            root.Q("mana-fill"),
            root.Q("mana-surface"),
            root.Q<Label>("mana-label"),
            "Ui/Shaders/OrbLiquidMana");
        Exp = new HudExpView(root.Q("exp-fill"), root.Q<Label>("exp-label"));
        Unit = new HudUnitFrame(root);
        Skills = new HudSkillBarBinder(root);
        Inventory = new HudInventoryView(root);
    }

    public void SetVisible(bool visible)
    {
        if (Root != null)
        {
            Root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    public void Tick()
    {
        Health.Tick();
        Mana.Tick();
    }
}
