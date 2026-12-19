using System;
using System.Collections.Generic;
using UnityEngine;
using GameServerInfo = ContinentOfCY.Shared.Messages.GameServerInfo;
using CharacterInfo = ContinentOfCY.Shared.Messages.CharacterInfo;
using CreateCharacterRequest = ContinentOfCY.Shared.Messages.CreateCharacterRequest;

public sealed class LoginView : MonoBehaviour
{
    public event Action<string, string, bool> AuthRequested;
    public event Action<string> ServerChosen;
    public event Action<CreateCharacterRequest> CharacterCreateRequested;
    public event Action<int> CharacterChosen;

    private string _username = "player";
    private string _password = "player";
    private string _status = "Login";
    private string _characterName = "Hero";
    private int _gender;
    private int _skin;
    private int _eye;
    private int _hair;
    private List<GameServerInfo> _servers = new List<GameServerInfo>();
    private List<CharacterInfo> _characters = new List<CharacterInfo>();
    private Vector2 _serverScroll;
    private enum Stage { Auth, Servers, Characters }
    private Stage _stage = Stage.Auth;

    public void SetStatus(string status) => _status = status;
    public void ShowServers(List<GameServerInfo> servers) { _servers = servers; _serverScroll = Vector2.zero; _stage = Stage.Servers; }
    public void ShowCharacters(List<CharacterInfo> characters) { _characters = characters; _stage = Stage.Characters; }
    public void Hide() { enabled = false; }

    private void OnGUI()
    {
        GUI.Box(new Rect(20, 20, 360, 420), "Continent Of CY");
        GUI.Label(new Rect(40, 50, 320, 24), _status);
        if (_stage == Stage.Auth) DrawAuth();
        else if (_stage == Stage.Servers) DrawServers();
        else DrawCharacters();
    }

    private void DrawAuth()
    {
        _username = GUI.TextField(new Rect(40, 90, 300, 24), _username);
        _password = GUI.PasswordField(new Rect(40, 124, 300, 24), _password, '*');
        if (GUI.Button(new Rect(40, 164, 140, 28), "Login")) AuthRequested?.Invoke(_username, _password, false);
        if (GUI.Button(new Rect(200, 164, 140, 28), "Register")) AuthRequested?.Invoke(_username, _password, true);
    }

    private void DrawServers()
    {
        var view = new Rect(40, 90, 300, 330);
        var contentHeight = Mathf.Max(330, _servers.Count * 36);
        _serverScroll = GUI.BeginScrollView(view, _serverScroll, new Rect(0, 0, 280, contentHeight));
        DrawServerButtons();
        GUI.EndScrollView();
    }

    private void DrawServerButtons()
    {
        var y = 0;
        foreach (var server in _servers)
        {
            if (GUI.Button(new Rect(0, y, 280, 28), server.Name)) ServerChosen?.Invoke(server.Key);
            y += 36;
        }
    }

    private void DrawCharacters()
    {
        var y = 90;
        foreach (var character in _characters)
        {
            if (GUI.Button(new Rect(40, y, 300, 28), character.Name)) CharacterChosen?.Invoke(character.Id);
            y += 32;
        }

        _characterName = GUI.TextField(new Rect(40, y + 10, 300, 24), _characterName);
        _gender = GUI.Toolbar(new Rect(40, y + 40, 300, 24), _gender, new[] { "Male", "Female" });
        _skin = Slider(40, y + 70, "Skin", _skin);
        _eye = Slider(40, y + 100, "Eyes", _eye);
        _hair = Slider(40, y + 130, "Hair", _hair);
        if (GUI.Button(new Rect(40, y + 170, 300, 28), "Create Character"))
        {
            CharacterCreateRequested?.Invoke(new CreateCharacterRequest
            {
                Name = _characterName,
                Gender = (byte)_gender,
                Skin = (byte)_skin,
                EyeColor = (byte)_eye,
                HairColor = (byte)_hair
            });
        }
    }

    private static int Slider(int x, int y, string label, int value)
    {
        GUI.Label(new Rect(x, y, 80, 24), label);
        return Mathf.RoundToInt(GUI.HorizontalSlider(new Rect(x + 80, y + 6, 220, 16), value, 0, 4));
    }
}
