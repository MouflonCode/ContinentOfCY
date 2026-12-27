using System;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class HudView : MonoBehaviour
{
    public event Action<string> ChatSubmitted;
    public event Action<int> SkillChosen;
    public event Action<byte> StanceChosen;
    private readonly SkillBarView _skillBar = new SkillBarView();
    private string _chat = string.Empty;
    private string _log = string.Empty;
    private bool _visible;
    private bool _cameraOrbit;
    private int _hp = 100;
    private int _maxHp = 100;
    private int _level = 1;
    private long _experience;
    private long _experienceToNext = 100;
    private bool _bound;
    public int SelectedSkillId => _skillBar.SelectedSkillId;
    public byte Stance => _skillBar.Stance;

    public void Show()
    {
        NamePlateSettings.Load();
        BindBar();
        _visible = true;
    }

    private void BindBar()
    {
        if (_bound)
        {
            return;
        }

        _skillBar.SkillChosen += skillId => SkillChosen?.Invoke(skillId);
        _skillBar.StanceChosen += stance => StanceChosen?.Invoke(stance);
        _bound = true;
    }

    private void Update()
    {
        if (!_visible || Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.f8Key.wasPressedThisFrame)
        {
            NamePlateSettings.CycleStyle();
        }
    }

    public void SetCameraOrbit(bool enabled)
    {
        _cameraOrbit = enabled;
    }

    public bool BlocksPointer(Vector2 screenPosition)
    {
        if (!_visible)
        {
            return false;
        }

        var gui = new Vector2(screenPosition.x, Screen.height - screenPosition.y);
        return ChatRect().Contains(gui) || ControlRect().Contains(gui) || HpRect().Contains(gui) || ExpRect().Contains(gui) || _skillBar.Blocks(gui);
    }

    public void AddLine(string line)
    {
        _log += line + "\n";
    }

    public void SetHp(int hp, int maxHp)
    {
        _maxHp = maxHp < 1 ? 1 : maxHp;
        _hp = hp < 0 ? 0 : hp;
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
    }

    private void OnGUI()
    {
        if (!_visible)
        {
            return;
        }

        GUI.Label(new Rect(10, 10, 420, 22), _cameraOrbit ? "Camera rotate/zoom: on, middle-drag (F10)" : "Camera rotate/zoom: off (F10)");
        GUI.Label(new Rect(10, 80, 220, 22), "HP: " + _hp + " / " + _maxHp);
        GUI.Label(ExpRect(), ProgressLine());
        DrawNamePlateControls();
        _skillBar.Draw();
        GUI.Box(ChatRect(), "Chat");
        GUI.Label(new Rect(20, Screen.height - 140, 400, 90), _log);
        _chat = GUI.TextField(new Rect(20, Screen.height - 45, 300, 24), _chat);
        if (GUI.Button(new Rect(330, Screen.height - 45, 80, 24), "Send") && _chat.Length > 0)
        {
            ChatSubmitted?.Invoke(_chat);
            _chat = string.Empty;
        }
    }

    private void DrawNamePlateControls()
    {
        GUI.Label(new Rect(10, 32, 280, 22), "Name plates: " + NamePlateSettings.StyleName + " (F8)");
        if (GUI.Button(new Rect(10, 54, 90, 22), "Style"))
        {
            NamePlateSettings.CycleStyle();
        }

        if (GUI.Button(new Rect(106, 54, 90, 22), "Size " + NamePlateSettings.SizeName))
        {
            NamePlateSettings.CycleSize();
        }
    }

    private static Rect ChatRect()
    {
        return new Rect(10, Screen.height - 160, 420, 150);
    }

    private static Rect ControlRect()
    {
        return new Rect(10, 10, 280, 70);
    }

    private string ProgressLine()
    {
        if (_experienceToNext <= 0)
        {
            return "Lv " + _level + "  EXP MAX";
        }

        return "Lv " + _level + "  EXP " + _experience + " / " + _experienceToNext;
    }

    private static long NextNeed(int level)
    {
        return ContinentOfCY.Shared.Progress.LevelCurve.NeedToAdvance(level);
    }

    private static Rect HpRect()
    {
        return new Rect(10, 80, 220, 22);
    }

    private static Rect ExpRect()
    {
        return new Rect(10, 102, 280, 22);
    }
}
