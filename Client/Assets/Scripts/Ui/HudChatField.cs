using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public sealed class HudChatField
{
    public event Action<string> Submitted;
    private TextField _field;
    private Button _send;
    private VisualElement _root;
    private int _enterFrame = -1;
    private bool _holdEnter;
    private bool _opening;

    public void Bind(VisualElement root, TextField field, Button send)
    {
        _root = root;
        _field = field;
        _send = send;
        BindSend();
        BindField();
        BindRoot();
    }

    public void Tick()
    {
        if (_field == null)
        {
            return;
        }

        ReleaseHold();
        if (EscapePressed())
        {
            Blur();
            return;
        }

        if (!EnterPressed() || EnterHandled())
        {
            return;
        }

        HandleEnter();
    }

    private void BindSend()
    {
        if (_send == null)
        {
            return;
        }

        _send.clicked += SendAndStay;
        _send.focusable = false;
    }

    private void BindField()
    {
        if (_field == null)
        {
            return;
        }

        _field.textEdition.placeholder = "Say, /w Name, /post";
        _field.textEdition.hidePlaceholderOnFocus = true;
        _field.RegisterCallback<FocusInEvent>(_ => HudChatGate.SetFocused(true));
        _field.RegisterCallback<FocusOutEvent>(_ => HudChatGate.SetFocused(false));
        _field.RegisterCallback<PointerDownEvent>(_ => KeepGate(), TrickleDown.TrickleDown);
        _field.RegisterCallback<KeyDownEvent>(OnKey, TrickleDown.TrickleDown);
        _field.RegisterCallback<NavigationSubmitEvent>(OnSubmit, TrickleDown.TrickleDown);
    }

    private void BindRoot()
    {
        if (_root == null)
        {
            return;
        }

        _root.RegisterCallback<KeyDownEvent>(OnRootKey, TrickleDown.TrickleDown);
        _root.RegisterCallback<NavigationSubmitEvent>(OnRootSubmit, TrickleDown.TrickleDown);
    }

    private void OnKey(KeyDownEvent evt)
    {
        if (!IsEnter(evt))
        {
            return;
        }

        TakeEnter(evt);
    }

    private void OnSubmit(NavigationSubmitEvent evt)
    {
        TakeEnter(evt);
    }

    private void OnRootKey(KeyDownEvent evt)
    {
        if (!IsEnter(evt))
        {
            return;
        }

        TakeEnter(evt);
    }

    private void OnRootSubmit(NavigationSubmitEvent evt)
    {
        TakeEnter(evt);
    }

    private void TakeEnter(EventBase evt)
    {
        if (!EnterHandled())
        {
            HandleEnter();
        }

        evt.StopPropagation();
    }

    private void HandleEnter()
    {
        MarkEnter();
        if (_holdEnter)
        {
            return;
        }

        if (HudChatFocus.Has(_field))
        {
            SendAndLeave();
            return;
        }

        Open();
    }

    private void Open()
    {
        if (_field == null || _opening)
        {
            return;
        }

        _opening = true;
        _holdEnter = true;
        HudChatGate.SetFocused(true);
        HudChatFocus.BeginEdit(_field);
        _opening = false;
    }

    private void KeepGate()
    {
        HudChatGate.SetFocused(true);
    }

    private void SendAndStay()
    {
        TrySend();
        Open();
    }

    private void SendAndLeave()
    {
        TrySend();
        Blur();
    }

    private void TrySend()
    {
        if (_field == null || _field.value.Length == 0)
        {
            return;
        }

        Submitted?.Invoke(_field.value);
        _field.value = string.Empty;
    }

    private void Blur()
    {
        _holdEnter = false;
        if (_field != null)
        {
            _field.Blur();
        }

        HudChatGate.ClearFocus();
    }

    private void ReleaseHold()
    {
        if (!EnterHeld())
        {
            _holdEnter = false;
        }
    }

    private void MarkEnter()
    {
        _enterFrame = Time.frameCount;
    }

    private bool EnterHandled()
    {
        return _enterFrame == Time.frameCount;
    }

    private static bool EnterPressed()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return false;
        }

        return keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame;
    }

    private static bool EnterHeld()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return false;
        }

        return keyboard.enterKey.isPressed || keyboard.numpadEnterKey.isPressed;
    }

    private static bool EscapePressed()
    {
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
    }

    private static bool IsEnter(KeyDownEvent evt)
    {
        return evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter || evt.character == '\n';
    }
}
