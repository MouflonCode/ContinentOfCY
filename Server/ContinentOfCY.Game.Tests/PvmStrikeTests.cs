using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class PvmStrikeTests
{
    [Fact]
    public void DefenseSubtractsFromHitDamage()
    {
        Assert.Equal(10, PvmStrike.DamageAfterDefense(12, 2));
        Assert.Equal(1, PvmStrike.DamageAfterDefense(12, 20));
    }

    [Fact]
    public void PhysicalHitUsesDefenseRate()
    {
        var attacker = Attacker(60);
        var target = Monster(defenseRate: 80, magicDefense: 0);
        Assert.Equal(0, PvmStrike.Resolve(attacker, target, Melee(), new AlwaysMissRoll()));
        Assert.Equal(12, PvmStrike.Resolve(attacker, target, Melee(), AlwaysHitRoll.Instance));
    }

    [Fact]
    public void SpellHitUsesMagicDefense()
    {
        var attacker = Attacker(60);
        var target = Monster(defenseRate: 0, magicDefense: 80);
        Assert.Equal(12, PvmStrike.Resolve(attacker, target, Melee(), AlwaysHitRoll.Instance));
        Assert.Equal(0, PvmStrike.Resolve(attacker, target, Bolt(), new AlwaysMissRoll()));
        Assert.Equal(14, PvmStrike.Resolve(attacker, target, Bolt(), AlwaysHitRoll.Instance));
    }

    [Fact]
    public void HitDamageSubtractsMonsterDefense()
    {
        var attacker = Attacker(60);
        var target = Monster(defenseRate: 0, magicDefense: 0);
        target.Defense = 3;
        Assert.Equal(9, PvmStrike.Resolve(attacker, target, Melee(), AlwaysHitRoll.Instance));
        Assert.Equal(11, PvmStrike.Resolve(attacker, target, Bolt(), AlwaysHitRoll.Instance));
    }

    private static WorldEntity Attacker(int attackRate)
    {
        return new WorldEntity { Kind = EntityKind.Player, AttackRate = attackRate };
    }

    private static WorldEntity Monster(int defenseRate, int magicDefense)
    {
        return new WorldEntity
        {
            Kind = EntityKind.Monster,
            DefenseRate = defenseRate,
            MagicDefense = magicDefense
        };
    }

    private static SkillDef Melee()
    {
        SkillCatalog.TryGet(SkillId.BasicAttack, out var skill);
        return skill;
    }

    private static SkillDef Bolt()
    {
        SkillCatalog.TryGet(SkillId.DummyBolt, out var skill);
        return skill;
    }
}
