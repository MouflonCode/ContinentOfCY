namespace ContinentOfCY.Shared.Combat
{
    public sealed class SkillDef
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte Kind { get; set; }
        public byte Delivery { get; set; }
        public byte WeaponNeed { get; set; }
        public float Range { get; set; }
        public int Damage { get; set; }
        public int CooldownMs { get; set; }
        public bool RepeatWhileLocked { get; set; }
        public float ProjectileSpeed { get; set; }
        public float Width { get; set; }
        public int Pierce { get; set; }
        public string AnimationKey { get; set; } = string.Empty;
        public string VfxKey { get; set; } = string.Empty;
    }
}
