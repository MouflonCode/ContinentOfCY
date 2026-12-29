using UnityEngine;
using UnityEngine.UIElements;

public sealed class GameChatHost : MonoBehaviour
{
    private const string ChildName = "GameChat";
    private UIDocument _document;
    private VisualElement _root;
    private bool _visible;

    public VisualElement Root => _root;

    public void Ensure()
    {
        EnsureDocument();
        BindRoot();
    }

    public void SetVisible(bool visible)
    {
        _visible = visible;
        Ensure();
        if (_root != null)
        {
            _root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    public bool BlocksPointer(Vector2 screen)
    {
        return HudPointer.Hits(_root, screen);
    }

    private void LateUpdate()
    {
        BindRoot();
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
            _document.panelSettings = GameChatPanel.Create();
        }

        if (_document.visualTreeAsset == null)
        {
            _document.visualTreeAsset = GameChatPanel.Tree();
        }

        _document.sortingOrder = 2;
    }

    private void BindRoot()
    {
        if (_document == null || _document.rootVisualElement == null)
        {
            return;
        }

        _root = _document.rootVisualElement;
        _root.pickingMode = PickingMode.Ignore;
        _root.style.display = _visible ? DisplayStyle.Flex : DisplayStyle.None;
    }

    private static T Existing<T>(T current, T found) where T : class
    {
        return current ?? found;
    }
}
