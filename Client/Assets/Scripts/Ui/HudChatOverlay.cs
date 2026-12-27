using System;
using UnityEngine;

public sealed class HudChatOverlay
{
    public event Action<string> Submitted;
    private string _chat = string.Empty;
    private string _log = string.Empty;

    public void AddLine(string line)
    {
        _log += line + "\n";
    }

    public bool Blocks(Vector2 gui)
    {
        return ChatRect().Contains(gui);
    }

    public void Draw()
    {
        GUI.Box(ChatRect(), "Chat");
        GUI.Label(LogRect(), _log);
        DrawField();
        DrawSend();
    }

    private void DrawField()
    {
        GUI.SetNextControlName(HudChatGate.FieldName);
        _chat = GUI.TextField(FieldRect(), _chat);
    }

    private void DrawSend()
    {
        if (!GUI.Button(SendRect(), "Send") || _chat.Length == 0)
        {
            return;
        }

        Submitted?.Invoke(_chat);
        _chat = string.Empty;
    }

    private static Rect ChatRect()
    {
        return new Rect(270, Screen.height - 270, 420, 150);
    }

    private static Rect LogRect()
    {
        return new Rect(280, Screen.height - 250, 400, 90);
    }

    private static Rect FieldRect()
    {
        return new Rect(280, Screen.height - 155, 300, 24);
    }

    private static Rect SendRect()
    {
        return new Rect(590, Screen.height - 155, 80, 24);
    }
}
