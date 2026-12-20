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

    private readonly CharacterCreateForm _create = new CharacterCreateForm();
    private CharacterCreatePreview _preview;
    private string _username = "player";
    private string _password = "player";
    private string _status = "Login";
    private List<GameServerInfo> _servers = new List<GameServerInfo>();
    private List<CharacterInfo> _characters = new List<CharacterInfo>();
    private Vector2 _serverScroll;
    private int _selectedCharacterId;
    private enum Stage { Auth, Servers, Characters }
    private Stage _stage = Stage.Auth;

    public CharacterAppearanceData CreateAppearance => _create.Appearance;
    public CharacterAppearanceData PreviewAppearance => _preview != null ? _preview.Appearance : CreateAppearance;
    public int SelectedCharacterId => _selectedCharacterId;

    public void SetStatus(string status) => _status = status;
    public void ShowServers(List<GameServerInfo> servers) { _servers = servers; _serverScroll = Vector2.zero; _stage = Stage.Servers; HidePreview(); }
    public void ShowCharacters(List<CharacterInfo> characters) { _characters = characters; _stage = Stage.Characters; BindCreate(); ShowCreatePreview(); }
    public void Hide() { enabled = false; HidePreview(); }

    private void Awake()
    {
        _create.CreateRequested += request => CharacterCreateRequested?.Invoke(request);
        _create.AppearanceChanged += OnCreateAppearanceChanged;
    }

    private void OnGUI()
    {
        GUI.Box(BoxRect(), "Continent Of CY");
        GUI.Label(new Rect(40, 50, 320, 24), _status);
        if (_stage == Stage.Auth) DrawAuth();
        else if (_stage == Stage.Servers) DrawServers();
        else DrawCharacters();
    }

    private Rect BoxRect()
    {
        return _stage == Stage.Characters ? new Rect(20, 20, 760, 720) : new Rect(20, 20, 360, 420);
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
        var y = DrawRoster();
        _create.Draw(new GuiOrigin(40, y + 10));
        DrawPreview();
        DrawEnter();
    }

    private int DrawRoster()
    {
        var y = 90;
        foreach (var character in _characters)
        {
            DrawRosterButton(character, y);
            y += 32;
        }

        return y;
    }

    private void DrawRosterButton(CharacterInfo character, int y)
    {
        var label = character.Id == _selectedCharacterId ? "[" + character.Name + "]" : character.Name;
        if (!GUI.Button(new Rect(40, y, 360, 28), label))
        {
            return;
        }

        SelectCharacter(character);
    }

    private void SelectCharacter(CharacterInfo character)
    {
        _selectedCharacterId = character.Id;
        ShowPreview(CharacterAppearanceMapper.From(character));
    }

    private void DrawPreview()
    {
        var previewRect = new Rect(442, 118, 296, 456);
        GUI.Box(new Rect(430, 90, 320, 520), "Preview");
        if (_preview != null && _preview.Texture != null)
        {
            GUI.DrawTexture(previewRect, _preview.Texture, ScaleMode.ScaleToFit, false);
            _preview.HandleGui(previewRect);
        }

        GUI.Label(new Rect(442, 578, 296, 18), "Drag to rotate/pan, scroll to zoom");
    }

    private void DrawEnter()
    {
        if (_selectedCharacterId == 0)
        {
            return;
        }

        if (GUI.Button(new Rect(430, 644, 320, 28), "Enter World"))
        {
            CharacterChosen?.Invoke(_selectedCharacterId);
        }
    }

    private void BindCreate()
    {
        _selectedCharacterId = 0;
    }

    private void ShowCreatePreview()
    {
        ShowPreview(_create.Appearance);
    }

    private void OnCreateAppearanceChanged(CharacterAppearanceData data)
    {
        if (_stage != Stage.Characters)
        {
            return;
        }

        _selectedCharacterId = 0;
        ShowPreview(data);
    }

    private void ShowPreview(CharacterAppearanceData data)
    {
        EnsurePreview();
        _preview.Show(data);
    }

    private void EnsurePreview()
    {
        if (_preview != null)
        {
            return;
        }

        _preview = gameObject.AddComponent<CharacterCreatePreview>();
    }

    private void HidePreview()
    {
        if (_preview != null)
        {
            _preview.Hide();
        }
    }
}
