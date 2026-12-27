using ContinentOfCY.Persistence;
using ContinentOfCY.Shared.Combat;

namespace ContinentOfCY.Game;

public sealed class CombatSettings
{
    public CombatSettings(int attackCooldownMs, int minAttackCooldownMs)
    {
        Apply(attackCooldownMs, minAttackCooldownMs);
    }

    public int AttackCooldownMs { get; private set; }
    public int MinAttackCooldownMs { get; private set; }

    public void Apply(int attackCooldownMs, int minAttackCooldownMs)
    {
        MinAttackCooldownMs = minAttackCooldownMs < 1 ? 1 : minAttackCooldownMs;
        AttackCooldownMs = CombatTiming.EffectiveCooldownMs(attackCooldownMs, MinAttackCooldownMs, 0);
    }

    public static CombatSettings FromEnv()
    {
        return new CombatSettings(
            Env.GetInt("ATTACK_COOLDOWN_MS", CombatTiming.DefaultAttackCooldownMs),
            Env.GetInt("MIN_ATTACK_COOLDOWN_MS", CombatTiming.DefaultMinAttackCooldownMs));
    }

    public int CooldownMs(WorldEntity attacker, int skillId)
    {
        if (!SkillCatalog.TryGet(skillId, out var skill))
        {
            return MinAttackCooldownMs;
        }

        var cooldown = skill.CooldownMs > 0 ? skill.CooldownMs : AttackCooldownMs;
        return CombatTiming.EffectiveCooldownMs(cooldown, MinAttackCooldownMs, attacker.AttackSpeedBonusMs);
    }

    public int JoinCooldownMs(WorldEntity attacker)
    {
        return CooldownMs(attacker, SkillId.BasicAttack);
    }
}
