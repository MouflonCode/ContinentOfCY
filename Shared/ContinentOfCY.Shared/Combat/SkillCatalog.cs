namespace ContinentOfCY.Shared.Combat
{
    public static class SkillCatalog
    {
        public const float MeleeRange = 2.5f;
        public const float RangedRange = 14f;
        public const float DefaultProjectileSpeed = 20f;

        private static readonly SkillDef[] Skills =
        {
            new SkillDef
            {
                Id = SkillId.BasicAttack,
                Name = "Standard Attack",
                Kind = SkillKind.Melee,
                Delivery = SkillDelivery.Melee,
                Range = MeleeRange,
                Damage = 12,
                CooldownMs = CombatTiming.DefaultAttackCooldownMs,
                RepeatWhileLocked = true,
                AnimationKey = "attack.melee",
                VfxKey = "vfx.melee"
            },
            Bow(SkillId.StandardRanged, "Standard Shot", 10, "attack.bow"),
            new SkillDef
            {
                Id = SkillId.DummySlash,
                Name = "Dummy Slash",
                Kind = SkillKind.Melee,
                Delivery = SkillDelivery.Melee,
                Range = MeleeRange,
                Damage = 18,
                CooldownMs = CombatTiming.DefaultAttackCooldownMs,
                RepeatWhileLocked = true,
                AnimationKey = "skill.slash",
                VfxKey = "vfx.melee"
            },
            Bow(SkillId.DummyShot, "Dummy Shot", 16, "skill.shot"),
            new SkillDef
            {
                Id = SkillId.DummyBolt,
                Name = "Dummy Bolt",
                Kind = SkillKind.Magic,
                Delivery = SkillDelivery.Projectile,
                Range = RangedRange,
                Damage = 14,
                CooldownMs = CombatTiming.DefaultAttackCooldownMs,
                RepeatWhileLocked = true,
                ProjectileSpeed = DefaultProjectileSpeed,
                AnimationKey = "skill.bolt",
                VfxKey = "vfx.bolt"
            },
            new SkillDef
            {
                Id = SkillId.DummyBeam,
                Name = "Dummy Beam",
                Kind = SkillKind.Magic,
                Delivery = SkillDelivery.Line,
                Range = RangedRange,
                Damage = 15,
                CooldownMs = CombatTiming.DefaultAttackCooldownMs,
                RepeatWhileLocked = true,
                Width = 0.8f,
                Pierce = 3,
                AnimationKey = "skill.beam",
                VfxKey = "vfx.beam"
            }
        };

        public static bool IsKnown(int skillId)
        {
            return TryGet(skillId, out _);
        }

        public static bool TryGet(int skillId, out SkillDef skill)
        {
            for (var i = 0; i < Skills.Length; i++)
            {
                if (Skills[i].Id != skillId)
                {
                    continue;
                }

                skill = Skills[i];
                return true;
            }

            skill = null!;
            return false;
        }

        public static bool RepeatWhileHeld(int skillId)
        {
            return RepeatWhileLocked(skillId);
        }

        public static bool RepeatWhileLocked(int skillId)
        {
            return TryGet(skillId, out var skill) && skill.RepeatWhileLocked;
        }

        public static bool IsStandard(int skillId)
        {
            return skillId == SkillId.BasicAttack || skillId == SkillId.StandardRanged;
        }

        public static bool UsesProjectile(int skillId)
        {
            return TryGet(skillId, out var skill) && skill.Delivery == SkillDelivery.Projectile;
        }

        private static SkillDef Bow(int id, string name, int damage, string animationKey)
        {
            return new SkillDef
            {
                Id = id,
                Name = name,
                Kind = SkillKind.WeaponRanged,
                Delivery = SkillDelivery.Projectile,
                WeaponNeed = WeaponNeed.Bow,
                Range = RangedRange,
                Damage = damage,
                CooldownMs = CombatTiming.DefaultAttackCooldownMs,
                RepeatWhileLocked = true,
                ProjectileSpeed = DefaultProjectileSpeed,
                AnimationKey = animationKey,
                VfxKey = "vfx.arrow"
            };
        }
    }
}
