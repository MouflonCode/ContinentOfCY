using ContinentOfCY.Shared.Combat;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class PvmCombatWorldTests
{
    [Fact]
    public void MissLeavesMonsterHpUnchanged()
    {
        var hit = Strike(new AlwaysMissRoll(), dummy => dummy.DefenseRate = 5);
        Assert.Equal(0, hit.Damage);
        Assert.Equal(80, hit.Hp);
    }

    [Fact]
    public void DefenseReducesMeleeDamage()
    {
        var hit = Strike(AlwaysHitRoll.Instance, dummy => dummy.Defense = 2);
        Assert.Equal(10, hit.Damage);
        Assert.Equal(70, hit.Hp);
    }

    private static StrikeResult Strike(ICombatRoll roll, Action<WorldEntity> setup)
    {
        var scene = new CombatWorld(roll);
        var player = scene.AddPlayer(2f, 0f);
        setup(scene.Dummy);
        scene.FaceDummy(player);
        scene.Lock(player, SkillId.BasicAttack);
        scene.Tick();
        var damage = scene.Hits.Count > 0 ? scene.Hits[0].Damage : -1;
        return new StrikeResult(damage, scene.Dummy.Hp);
    }

    private readonly record struct StrikeResult(int Damage, int Hp);
}
