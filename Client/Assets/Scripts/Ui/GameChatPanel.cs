using UnityEngine;
using UnityEngine.UIElements;

public static class GameChatPanel
{
    public static PanelSettings Create()
    {
        return Object.Instantiate(GameHudPanel.Create());
    }

    public static VisualTreeAsset Tree()
    {
        return Resources.Load<VisualTreeAsset>("Ui/GameChat");
    }
}
