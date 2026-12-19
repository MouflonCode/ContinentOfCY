using System;
using UnityEngine;

public sealed class HudView : MonoBehaviour
{
    public event Action<string> ChatSubmitted;
    private string _chat = string.Empty;
    private string _log = string.Empty;
    private bool _visible;
    private bool _cameraOrbit;

    public void Show()
    {
        _visible = true;
    }

    public void SetCameraOrbit(bool enabled)
    {
        _cameraOrbit = enabled;
    }

    public void AddLine(string line)
    {
        _log += line + "\n";
    }

    private void OnGUI()
    {
        if (!_visible)
        {
            return;
        }

        GUI.Label(new Rect(10, 10, 320, 22), _cameraOrbit ? "Camera rotate/zoom: on (F10)" : "Camera rotate/zoom: off (F10)");
        GUI.Box(new Rect(10, Screen.height - 160, 420, 150), "Chat");
        GUI.Label(new Rect(20, Screen.height - 140, 400, 90), _log);
        _chat = GUI.TextField(new Rect(20, Screen.height - 45, 300, 24), _chat);
        if (GUI.Button(new Rect(330, Screen.height - 45, 80, 24), "Send") && _chat.Length > 0)
        {
            ChatSubmitted?.Invoke(_chat);
            _chat = string.Empty;
        }
    }
}
