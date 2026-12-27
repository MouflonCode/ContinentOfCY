using UnityEngine;
using UnityEngine.UIElements;

public sealed class GameHudHost : MonoBehaviour
{
    private UIDocument _document;
    private GameHudBinder _binder;
    private CharacterPortraitPreview _portrait;
    private bool _hudVisible;
    public GameHudBinder Binder => _binder;
    public CharacterPortraitPreview Portrait => _portrait;
    public WorldView World;

    public void Ensure()
    {
        EnsureDocument();
        EnsurePortrait();
        BindIfNeeded();
    }

    public void SetVisible(bool visible)
    {
        _hudVisible = visible;
        Ensure();
        if (_binder != null)
        {
            _binder.SetVisible(visible);
        }

        SetPortrait(visible);
    }

    public bool BlocksPointer(Vector2 screen)
    {
        return _binder != null && HudPointer.Hits(_binder.Root, screen);
    }

    private void LateUpdate()
    {
        BindIfNeeded();
        SyncLoadout();
        SyncPortrait();
        TickOrbs();
    }

    private void EnsureDocument()
    {
        _document = Existing(_document, GetComponent<UIDocument>());
        if (_document == null)
        {
            CreateDocument();
            return;
        }

        if (_document.panelSettings == null)
        {
            _document.panelSettings = GameHudPanel.Create();
        }

        if (_document.visualTreeAsset == null)
        {
            _document.visualTreeAsset = GameHudPanel.Tree();
        }
    }

    private void EnsurePortrait()
    {
        _portrait = Existing(_portrait, GetComponent<CharacterPortraitPreview>());
        if (_portrait == null)
        {
            CreatePortrait();
        }
    }

    private void BindIfNeeded()
    {
        if (_binder == null)
        {
            BindTree();
        }
    }

    private static T Existing<T>(T current, T found) where T : class
    {
        return current ?? found;
    }

    private void CreateDocument()
    {
        _document = gameObject.AddComponent<UIDocument>();
        _document.panelSettings = GameHudPanel.Create();
        _document.visualTreeAsset = GameHudPanel.Tree();
    }

    private void BindTree()
    {
        if (_document == null || _document.rootVisualElement == null)
        {
            return;
        }

        _binder = new GameHudBinder(_document.rootVisualElement);
        _binder.Inventory.ToggleRequested += _binder.Inventory.Toggle;
        _binder.Inventory.CloseRequested += _binder.Inventory.Close;
        _binder.SetVisible(_hudVisible);
    }

    private void CreatePortrait()
    {
        _portrait = gameObject.AddComponent<CharacterPortraitPreview>();
        _portrait.World = World;
        _portrait.enabled = false;
    }

    private void SetPortrait(bool visible)
    {
        _portrait.World = World;
        if (visible)
        {
            _portrait.Show();
            return;
        }

        _portrait.Hide();
    }

    private void SyncLoadout()
    {
        if (_binder == null || World == null)
        {
            return;
        }

        var binder = World.Look.Binder(World.LocalPlayerId);
        _binder.Inventory.BindLoadout(binder != null ? binder.Loadout : null);
    }

    private void SyncPortrait()
    {
        if (_binder != null && _portrait != null)
        {
            _binder.Unit.SetPortrait(_portrait.Texture);
        }
    }

    private void TickOrbs()
    {
        if (_hudVisible && _binder != null)
        {
            _binder.Tick();
        }
    }
}
