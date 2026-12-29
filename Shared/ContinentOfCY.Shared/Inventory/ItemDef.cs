namespace ContinentOfCY.Shared.Inventory
{
    public sealed class ItemDef
    {
        public string Key { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public byte Kind { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public bool Stackable { get; set; }
        public int MaxStack { get; set; }
        public byte EquipSlot { get; set; } = ItemEquip.None;
        public byte Hands { get; set; }
        public ushort Classes { get; set; }
        public bool StoresInQuiver { get; set; }
        public bool NeedsEquippedBow { get; set; }
        public bool PairsWithQuiver { get; set; }
        public int HoldCount { get; set; }
        public string WeaponType { get; set; } = string.Empty;
        public int AttackMin { get; set; }
        public int AttackMax { get; set; }
        public int SpellDamage { get; set; }
        public int Defense { get; set; }

        public bool TwoHanded => Hands == ItemHands.Two;
    }
}
