using System;
using ContinentOfCY.Shared.Inventory;
using UnityEngine.UIElements;

public sealed class HudInventoryView
{
    public event Action ToggleRequested;
    public event Action CloseRequested;
    public event Action WearChanged;
    private readonly VisualElement _window;
    private readonly HudEquipSlots _equipment;
    private readonly HudBagGrid _storage;
    private readonly InventoryBag _bag;
    private readonly EquipmentWear _wear = new EquipmentWear();
    private readonly HudEquipDrag _unequip;
    public bool Open { get; private set; }
    public EquipmentWear Wear => _wear;
    public InventoryBag Bag => _bag;

    public HudInventoryView(VisualElement root)
    {
        _window = root.Q("inventory-window");
        _equipment = new HudEquipSlots(root);
        _bag = StarterBag.Create();
        _storage = new HudBagGrid(root.Q("bag-grid"));
        _storage.BindTip(root);
        _storage.Bind(_bag);
        _storage.Drag.BindEquip(_equipment);
        _equipment.Bind(_bag, _wear);
        _unequip = new HudEquipDrag(_equipment, _storage);
        Bind(root.Q<Button>("inventory-button"), RequestToggle);
        Bind(root.Q<Button>("inventory-close"), RequestClose);
        SetOpen(false);
    }

    public void BindLoadout(EquipmentLoadout loadout)
    {
        HudWornLoadout.Write(loadout, _wear);
    }

    public void Refresh()
    {
        _storage.Paint();
        _equipment.Paint();
    }

    public void RaiseWear()
    {
        WearChanged?.Invoke();
    }

    public static void NotifyWear()
    {
        Live?.RaiseWear();
    }

    public static HudInventoryView Live { get; private set; }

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
        Live = this;
        Open = open;
        if (_window != null)
        {
            _window.EnableInClassList("hidden", !open);
        }

        if (!open)
        {
            _storage.HideTip();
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
