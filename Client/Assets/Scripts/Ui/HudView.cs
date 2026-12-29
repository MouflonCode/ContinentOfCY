using System;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Progress;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-20)]
public sealed class HudView : MonoBehaviour
{
    public event Action<string> ChatSubmitted;
    public event Action<int> SkillChosen;
    public event Action<byte> StanceChosen;
    public WorldView World;
    private readonly SkillBarView _skillBar = new SkillBarView();
    private readonly HudChatOverlay _chat = new HudChatOverlay();
    private readonly HudDebugOverlay _debug = new HudDebugOverlay();
    private GameHudHost _host;
    private GameChatHost _chatHost;
    private GameInventoryHost _inventoryHost;
    private string _hero = "Hero";
    private bool _visible;
    private int _hp = 100;
    private int _maxHp = 100;
    private int _mana = HudVitals.DefaultMana;
    private int _maxMana = HudVitals.DefaultMaxMana;
    private int _level = 1;
    private long _experience;
    private long _experienceToNext = 100;
    private GameHudBinder _boundBinder;
    public int SelectedSkillId => _skillBar.SelectedSkillId;
    public byte Stance => _skillBar.Stance;
    public int HoveredSkillId => _skillBar.HoveredSkillId;
    public int MaxHp => _maxHp;
    public int MaxMana => _maxMana;

    private void Awake()
    {
        _chat.Submitted += text => ChatSubmitted?.Invoke(text);
    }

    public void Show()
    {
        NamePlateSettings.Load();
        EnsureHost();
        EnsureChat();
        EnsureInventory();
        BindBar();
        BindChat();
        _visible = true;
        _host.SetVisible(true);
        _chatHost.SetVisible(true);
        _inventoryHost.SetVisible(true);
        Paint();
    }

    public void SetCameraOrbit(bool enabled)
    {
        _debug.SetCameraOrbit(enabled);
    }

    public int SkillIdForHotkey(int digit)
    {
        return _skillBar.SkillIdForHotkey(digit);
    }

    public void AssignHoveredHotkey(int digit)
    {
        _skillBar.AssignHoveredHotkey(digit);
    }

    public void SelectSkill(int skillId)
    {
        _skillBar.SelectSkill(skillId);
    }

    public void ShowStance(byte stance)
    {
        _skillBar.ShowStance(stance);
        StanceChosen?.Invoke(stance);
    }

    public bool BlocksPointer(Vector2 screenPosition)
    {
        if (!_visible)
        {
            return false;
        }

        var gui = GuiPoint(screenPosition);
        return _chat.Blocks(screenPosition) || ChatBlocks(screenPosition) || InventoryBlocks(screenPosition) || _debug.Blocks(gui) || HostBlocks(screenPosition);
    }

    public void AddChat(ChatBroadcast chat)
    {
        _chat.AddLine(HudChatMap.From(chat));
    }

    public void AddSystem(string line)
    {
        _chat.Add(HudChatKind.System, line);
    }

    public void AddCombat(string line)
    {
        _chat.Add(HudChatKind.Combat, line);
    }

    public void SetIdentity(string name)
    {
        _hero = string.IsNullOrEmpty(name) ? "Hero" : name;
        _chat.SetHero(_hero);
        Paint();
    }

    public void SetHp(int hp, int maxHp)
    {
        _maxHp = HudVitals.SafeMax(maxHp);
        _hp = HudVitals.Clamp(hp, _maxHp);
        Paint();
    }

    public void SetMana(int mana, int maxMana)
    {
        _maxMana = HudVitals.SafeMax(maxMana);
        _mana = HudVitals.Clamp(mana, _maxMana);
        Paint();
    }

    public void SetProgress(int level, long experience)
    {
        SetProgress(level, experience, NextNeed(level));
    }

    public void SetProgress(int level, long experience, long experienceToNext)
    {
        _level = level < 1 ? 1 : level;
        _experience = experience < 0 ? 0 : experience;
        _experienceToNext = experienceToNext < 0 ? 0 : experienceToNext;
        Paint();
    }

    private void Update()
    {
        if (!_visible)
        {
            return;
        }

        RestoreToolkit();
        _chat.Tick();
        ReadHotkeys();
        ReadNamePlateKey();
    }

    private void OnGUI()
    {
        if (!_visible)
        {
            HudChatGate.ClearFocus();
            return;
        }

        _debug.Draw();
    }

    private void EnsureHost()
    {
        _host = FindHost();
        _host.World = World;
        _host.Ensure();
    }

    private GameHudHost FindHost()
    {
        var host = _host != null ? _host : GetComponent<GameHudHost>();
        if (host == null)
        {
            host = gameObject.AddComponent<GameHudHost>();
        }

        _host = host;
        return host;
    }

    private void RestoreToolkit()
    {
        EnsureHost();
        EnsureChat();
        EnsureInventory();
        BindChat();
        _chatHost.SetVisible(true);
        _inventoryHost.SetVisible(true);
        if (_host.Binder == null)
        {
            return;
        }

        BindBar();
        _host.SetVisible(true);
        Paint();
    }

    private void BindBar()
    {
        if (_host.Binder == null || _host.Binder == _boundBinder)
        {
            return;
        }

        if (_boundBinder == null)
        {
            _skillBar.SkillChosen += skillId => SkillChosen?.Invoke(skillId);
            _skillBar.StanceChosen += stance => StanceChosen?.Invoke(stance);
        }

        _skillBar.Bind(_host.Binder.Skills);
        _boundBinder = _host.Binder;
    }

    private void EnsureChat()
    {
        _chatHost = FindChat();
        _chatHost.Ensure();
    }

    private GameChatHost FindChat()
    {
        var host = _chatHost != null ? _chatHost : GetComponent<GameChatHost>();
        if (host == null)
        {
            host = gameObject.AddComponent<GameChatHost>();
        }

        _chatHost = host;
        return host;
    }

    private void EnsureInventory()
    {
        _inventoryHost = FindInventory();
        _inventoryHost.World = World;
        _inventoryHost.Hud = this;
        _inventoryHost.Ensure();
    }

    private GameInventoryHost FindInventory()
    {
        var host = _inventoryHost != null ? _inventoryHost : GetComponent<GameInventoryHost>();
        if (host == null)
        {
            host = gameObject.AddComponent<GameInventoryHost>();
        }

        _inventoryHost = host;
        return host;
    }

    private void BindChat()
    {
        if (_chatHost != null)
        {
            _chat.Bind(_chatHost.Root);
        }
    }

    private void Paint()
    {
        if (!CanPaint())
        {
            return;
        }

        _host.Binder.Health.Set(_hp, _maxHp);
        _host.Binder.Mana.Set(_mana, _maxMana);
        _host.Binder.Exp.Set(_level, _experience, _experienceToNext);
        _host.Binder.Unit.SetIdentity(_hero, _level);
        _host.Binder.Unit.SetHp(_hp, _maxHp);
        _host.Binder.Unit.SetMana(_mana, _maxMana);
    }

    private void ReadHotkeys()
    {
        if (!CanToggleInventory())
        {
            return;
        }

        if (HudHotkeys.InventoryPressed())
        {
            _inventoryHost.Inventory.Toggle();
            return;
        }

        CloseIfAsked();
    }

    private void CloseIfAsked()
    {
        if (HudHotkeys.ClosePressed())
        {
            _inventoryHost.Inventory.Close();
        }
    }

    private void ReadNamePlateKey()
    {
        if (HudChatGate.Focused())
        {
            return;
        }

        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.f8Key.wasPressedThisFrame)
        {
            NamePlateSettings.CycleStyle();
        }
    }

    private bool CanPaint()
    {
        return _host != null && _host.Binder != null;
    }

    private bool CanToggleInventory()
    {
        return !HudChatGate.Focused() && InventoryReady();
    }

    private bool InventoryReady()
    {
        return _visible && _inventoryHost != null && _inventoryHost.Inventory != null;
    }

    private bool HostBlocks(Vector2 screenPosition)
    {
        return _host != null && _host.BlocksPointer(screenPosition);
    }

    private bool ChatBlocks(Vector2 screenPosition)
    {
        return _chatHost != null && _chatHost.BlocksPointer(screenPosition);
    }

    private bool InventoryBlocks(Vector2 screenPosition)
    {
        return _inventoryHost != null && _inventoryHost.BlocksPointer(screenPosition);
    }

    private static Vector2 GuiPoint(Vector2 screenPosition)
    {
        return new Vector2(screenPosition.x, Screen.height - screenPosition.y);
    }

    private static long NextNeed(int level)
    {
        return LevelCurve.NeedToAdvance(level);
    }
}
