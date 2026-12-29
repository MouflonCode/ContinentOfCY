using ContinentOfCY.Shared.Inventory;
using UnityEngine.UIElements;

public static class HudBagItemView
{
    public static VisualElement Make(BagItem item, ItemDef def)
    {
        var view = new VisualElement();
        view.AddToClassList("bag-item");
        view.userData = item.InstanceId;
        Place(view, item, def);
        view.Add(Icon(item, def));
        view.Add(Name(def));
        AddCount(view, item, def);
        return view;
    }

    public static void Place(VisualElement view, BagItem item, ItemDef def)
    {
        PlaceAt(view, item.X, item.Y, def);
    }

    public static void PlaceAt(VisualElement view, int x, int y, ItemDef def)
    {
        view.style.left = HudBagMetrics.ItemLeft(x);
        view.style.top = HudBagMetrics.ItemTop(y);
        view.style.width = HudBagMetrics.ItemWidth(def.Width);
        view.style.height = HudBagMetrics.ItemHeight(def.Height);
    }

    private static VisualElement Icon(BagItem item, ItemDef def)
    {
        if (ItemPrefabLookup.TryGet(def.Key, out _))
        {
            return InventoryModelBind.Make(item.InstanceId, "bag-item-icon");
        }

        var icon = new VisualElement();
        icon.AddToClassList("bag-item-icon");
        icon.pickingMode = PickingMode.Ignore;
        var texture = HudBagIcons.TextureFor(def);
        if (texture != null)
        {
            icon.style.backgroundImage = texture;
        }

        return icon;
    }

    private static Label Name(ItemDef def)
    {
        var label = new Label(def.Name);
        label.AddToClassList("bag-item-name");
        label.pickingMode = PickingMode.Ignore;
        return label;
    }

    private static void AddCount(VisualElement view, BagItem item, ItemDef def)
    {
        if (!def.Stackable)
        {
            return;
        }

        var count = new Label(item.Count.ToString());
        count.AddToClassList("bag-item-count");
        count.pickingMode = PickingMode.Ignore;
        view.Add(count);
    }
}
