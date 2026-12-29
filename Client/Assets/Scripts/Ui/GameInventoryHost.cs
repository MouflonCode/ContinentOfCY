using ContinentOfCY.Shared.Inventory;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class GameInventoryHost : MonoBehaviour
{
    private const string ChildName = "GameInventory";
    private UIDocument _document;
    private VisualElement _root;
    private HudInventoryView _view;
    private VisualElement _boundRoot;
    private InventoryModelStage _models;
    private bool _visible;
    private byte _stance = 255;
    private int _wearStamp = int.MinValue;
    public WorldView World;
    public HudView Hud;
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
        TickModels();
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
        _view.WearChanged += SyncLoadout;
        _boundRoot = _root;
        _stance = 255;
        _wearStamp = int.MinValue;
    }

    private void SyncLoadout()
    {
        if (_view == null || World == null)
        {
            return;
        }

        var binder = World.Look.Binder(World.LocalPlayerId);
        if (binder == null)
        {
            return;
        }

        _view.BindLoadout(binder.Loadout);
        var stamp = HudLoadoutStamp.Hash(binder.Loadout);
        if (stamp != _wearStamp)
        {
            _wearStamp = stamp;
            World.Look.ApplyLoadout(World.LocalPlayerId, binder.Loadout);
        }

        SyncStance();
    }

    private void TickModels()
    {
        _models = Existing(_models, GetComponent<InventoryModelStage>());
        if (_models == null)
        {
            _models = gameObject.AddComponent<InventoryModelStage>();
        }

        var show = _visible && _view != null && _view.Open;
        _models.Tick(_view, _root, show);
    }

    private void SyncStance()
    {
        var stance = ItemEquipStance.FromWear(_view.Wear);
        if (stance == _stance)
        {
            return;
        }

        _stance = stance;
        if (Hud != null)
        {
            Hud.ShowStance(stance);
        }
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
