namespace ContinentOfCY.Shared.Inventory
{
    public sealed class ItemDef
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte Kind { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public bool Stackable { get; set; }
        public int MaxStack { get; set; }
        public int VisualId { get; set; }
        public byte EquipSlot { get; set; } = ItemEquip.None;
    }
}
