using System;
using UnityEngine.UIElements;

public sealed class HudInventoryView
{
    public event Action ToggleRequested;
    public event Action CloseRequested;
    private readonly VisualElement _window;
    private readonly HudEquipSlots _equipment;
    public bool Open { get; private set; }

    public HudInventoryView(VisualElement root)
    {
        _window = root.Q("inventory-window");
        _equipment = new HudEquipSlots(root);
        HudBagGrid.Fill(root.Q("bag-grid"));
        Bind(root.Q<Button>("inventory-button"), RequestToggle);
        Bind(root.Q<Button>("inventory-close"), RequestClose);
        SetOpen(false);
    }

    public void BindLoadout(EquipmentLoadout loadout)
    {
        _equipment.Bind(loadout);
    }

    public void Toggle()
    {
        SetOpen(!Open);
    }

    public void Close()
    {
        SetOpen(false);
    }

    private void RequestToggle()
    {
        ToggleRequested?.Invoke();
    }

    private void RequestClose()
    {
        CloseRequested?.Invoke();
    }

    private void SetOpen(bool open)
    {
        Open = open;
        if (_window != null)
        {
            _window.EnableInClassList("hidden", !open);
        }
    }

    private static void Bind(Button button, Action action)
    {
        if (button != null)
        {
            button.clicked += action;
        }
    }
}
