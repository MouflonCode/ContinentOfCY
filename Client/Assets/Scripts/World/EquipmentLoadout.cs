using ContinentOfCY.Shared.Equipment;

public sealed class EquipmentLoadout
{
    private readonly int[] _items = new int[EquipmentSlot.Count];

    public VisualMaskFlags Mask { get; private set; }

    public int Get(byte slot)
    {
        return EquipmentSlot.IsKnown(slot) ? _items[slot] : VisualItemId.None;
    }

    public void Set(byte slot, int itemId)
    {
        if (!EquipmentSlot.IsKnown(slot))
        {
            return;
        }

        _items[slot] = itemId;
    }

    public void Clear()
    {
        for (var i = 0; i < _items.Length; i++)
        {
            _items[i] = VisualItemId.None;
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
}
