using UnityEngine;
using UnityEngine.UIElements;

public static class GameInventoryPanel
{
    public static PanelSettings Create()
    {
        return Object.Instantiate(GameHudPanel.Create());
    }

    public static VisualTreeAsset Tree()
    {
        return Resources.Load<VisualTreeAsset>("Ui/GameInventory");
    }
}
