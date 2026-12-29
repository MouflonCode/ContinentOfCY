using UnityEngine;
using UnityEngine.UIElements;

public sealed class GameInventoryHost : MonoBehaviour
{
    private const string ChildName = "GameInventory";
    private UIDocument _document;
    private VisualElement _root;
    private HudInventoryView _view;
    private VisualElement _boundRoot;
    private bool _visible;
    public WorldView World;
    public HudInventoryView Inventory => _view;

    public void Ensure()
    {
        EnsureDocument();
        BindRoot();
        BindView();
    }

    public void SetVisible(bool visible)
    {
        _visible = visible;
        Ensure();
        ShowRoot(visible);
    }

    public bool BlocksPointer(Vector2 screen)
    {
        return HudPointer.Hits(_root, screen);
    }

    private void LateUpdate()
    {
        BindRoot();
        BindView();
        SyncLoadout();
    }

    private void EnsureDocument()
    {
        var child = EnsureChild();
        _document = Existing(_document, child.GetComponent<UIDocument>());
        if (_document == null)
        {
            CreateDocument(child);
            return;
        }

        ApplyAssets();
    }

    private GameObject EnsureChild()
    {
        var found = GameObject.Find(ChildName);
        if (found != null)
        {
            found.transform.SetParent(null, false);
            return found;
        }

        return new GameObject(ChildName);
    }

    private void CreateDocument(GameObject child)
    {
        _document = child.AddComponent<UIDocument>();
        ApplyAssets();
    }

    private void ApplyAssets()
    {
        if (_document.panelSettings == null)
        {
            _document.panelSettings = GameInventoryPanel.Create();
        }

        if (_document.visualTreeAsset == null)
        {
            _document.visualTreeAsset = GameInventoryPanel.Tree();
        }

        _document.sortingOrder = 1;
    }

    private void BindRoot()
    {
        if (_document == null || _document.rootVisualElement == null)
        {
            return;
        }

        _root = _document.rootVisualElement;
        _root.pickingMode = PickingMode.Ignore;
        ShowRoot(_visible);
    }

    private void BindView()
    {
        if (_root == null || _boundRoot == _root)
        {
            return;
        }

        _view = new HudInventoryView(_root);
        _view.ToggleRequested += _view.Toggle;
        _view.CloseRequested += _view.Close;
        _boundRoot = _root;
    }

    private void SyncLoadout()
    {
        if (_view == null || World == null)
        {
            return;
        }

        var binder = World.Look.Binder(World.LocalPlayerId);
        _view.BindLoadout(binder != null ? binder.Loadout : null);
    }

    private void ShowRoot(bool visible)
    {
        if (_root != null)
        {
            _root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    private static T Existing<T>(T current, T found) where T : class
    {
        return current ?? found;
    }
}
