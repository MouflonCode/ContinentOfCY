using ContinentOfCY.Persistence;
using ContinentOfCY.Shared.Combat;

namespace ContinentOfCY.Game;

public sealed class CombatSettings
{
    public CombatSettings(int attackCooldownMs, int minAttackCooldownMs)
    {
        MinAttackCooldownMs = minAttackCooldownMs < 1 ? 1 : minAttackCooldownMs;
        AttackCooldownMs = CombatTiming.EffectiveCooldownMs(attackCooldownMs, MinAttackCooldownMs, 0);
    }

    public int AttackCooldownMs { get; }
    public int MinAttackCooldownMs { get; }

    public static CombatSettings FromEnv()
    {
        return new CombatSettings(
            Env.GetInt("ATTACK_COOLDOWN_MS", CombatTiming.DefaultAttackCooldownMs),
            Env.GetInt("MIN_ATTACK_COOLDOWN_MS", CombatTiming.DefaultMinAttackCooldownMs));
    }

    public int CooldownMs(WorldEntity attacker, int skillId)
    {
        if (!SkillCatalog.IsKnown(skillId))
        {
            return MinAttackCooldownMs;
        }

        return CombatTiming.EffectiveCooldownMs(AttackCooldownMs, MinAttackCooldownMs, attacker.AttackSpeedBonusMs);
    }

    public int JoinCooldownMs(WorldEntity attacker)
    {
        return CooldownMs(attacker, SkillId.BasicAttack);
    }
}
