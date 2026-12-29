using ContinentOfCY.Shared.Equipment;

public sealed class EquipmentLoadout
{
    private readonly string[] _items = new string[EquipmentSlot.Count];

    public VisualMaskFlags Mask { get; private set; }

    public string Get(byte slot)
    {
        return EquipmentSlot.IsKnown(slot) ? Key(_items[slot]) : string.Empty;
    }

    public void Set(byte slot, string itemKey)
    {
        if (!EquipmentSlot.IsKnown(slot))
        {
            return;
        }

        _items[slot] = Key(itemKey);
    }

    public void Clear()
    {
        for (var i = 0; i < _items.Length; i++)
        {
            _items[i] = string.Empty;
        }

        Mask = VisualMaskFlags.None;
    }

    public void SetMask(VisualMaskFlags mask)
    {
        Mask = mask;
    }

    public EquipmentLoadout Clone()
    {
        var copy = new EquipmentLoadout();
        for (byte slot = 0; slot < EquipmentSlot.Count; slot++)
        {
            copy.Set(slot, Get(slot));
        }

        copy.SetMask(Mask);
        return copy;
    }

    private static string Key(string itemKey)
    {
        return itemKey ?? string.Empty;
    }
}
