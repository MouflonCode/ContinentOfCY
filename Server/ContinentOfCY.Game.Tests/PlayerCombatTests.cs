using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class PlayerCombatTests
{
    [Fact]
    public void MeleeLockChasesThenHits()
    {
        var chase = ChaseIntoRange(8f, WeaponStance.Unarmed, 40);
        Assert.Contains(chase.Scene.Hits, hit => hit.SkillId == SkillId.BasicAttack && hit.Damage == 12);
        Assert.True(CombatResolver.Within(chase.Player, chase.Scene.Dummy, SkillCatalog.MeleeRange));
    }

    [Fact]
    public void BowLockChasesThenFires()
    {
        var chase = ChaseIntoRange(20f, WeaponStance.Bow, 30);
        Assert.Contains(chase.Scene.Shots, shot => shot.SkillId == SkillId.StandardRanged);
        Assert.True(CombatResolver.Within(chase.Player, chase.Scene.Dummy, SkillCatalog.RangedRange));
    }

    [Fact]
    public void BowLockFiresFromRange()
    {
        var scene = new CombatWorld();
        var player = scene.AddPlayer(8f, 0f);
        scene.Combat.SetStance(player, WeaponStance.Bow);
        scene.FaceDummy(player);
        scene.Lock(player, SkillId.BasicAttack);
        scene.Tick();
        Assert.Single(scene.Shots);
        Assert.Equal(SkillId.StandardRanged, scene.Shots[0].SkillId);
        Assert.Empty(scene.Hits);
    }

    [Fact]
    public void ProjectileDamageLandsAfterTravel()
    {
        var scene = new CombatWorld();
        var player = scene.AddPlayer(8f, 0f);
        scene.Combat.SetStance(player, WeaponStance.Bow);
        scene.FaceDummy(player);
        scene.Lock(player, SkillId.BasicAttack);
        scene.Tick();
        Assert.Empty(scene.Hits);
        scene.Advance(20);
        Assert.Contains(scene.Hits, hit => hit.SkillId == SkillId.StandardRanged && hit.Damage == 10);
    }

    [Fact]
    public void MoveCancelsLock()
    {
        var scene = new CombatWorld();
        var player = scene.AddPlayer(2f, 0f);
        scene.Lock(player, SkillId.BasicAttack);
        scene.Combat.Cancel(player);
        scene.Advance(5);
        Assert.Empty(scene.Hits);
        Assert.Equal(80, scene.Dummy.Hp);
    }

    [Fact]
    public void DeathDropsLockAndRespawnDoesNotResume()
    {
        var scene = new CombatWorld();
        var player = scene.AddPlayer(8f, 0f);
        scene.Lock(player, SkillId.DummySlash);
        scene.Dummy.Hp = 0;
        scene.Tick();
        Assert.False(scene.LockActive(player));
        var x = player.X;
        var z = player.Z;
        scene.Dummy.Hp = scene.Dummy.MaxHp;
        scene.Dummy.Present = true;
        scene.Advance(20);
        Assert.False(scene.LockActive(player));
        Assert.Empty(scene.Hits);
        Assert.Equal(x, player.X);
        Assert.Equal(z, player.Z);
    }

    [Fact]
    public void StanceSelectsStandardAttack()
    {
        var scene = new CombatWorld();
        var player = scene.AddPlayer(2f, 0f);
        scene.FaceDummy(player);
        scene.Lock(player, SkillId.BasicAttack);
        scene.Tick();
        Assert.Contains(scene.Hits, hit => hit.SkillId == SkillId.BasicAttack);

        var ranged = new CombatWorld();
        var bowman = ranged.AddPlayer(8f, 0f);
        ranged.Combat.SetStance(bowman, WeaponStance.Bow);
        ranged.FaceDummy(bowman);
        ranged.Lock(bowman, SkillId.BasicAttack);
        ranged.Tick();
        Assert.Single(ranged.Shots);
        Assert.Equal(SkillId.StandardRanged, ranged.Shots[0].SkillId);
    }

    [Fact]
    public void DummySlashClosesAndHits()
    {
        var scene = new CombatWorld();
        var player = scene.AddPlayer(8f, 0f);
        scene.Lock(player, SkillId.DummySlash);
        scene.Advance(40);
        Assert.Contains(scene.Hits, hit => hit.SkillId == SkillId.DummySlash && hit.Damage == 18);
    }

    [Fact]
    public void DummyShotFiresThenHits()
    {
        AssertProjectileSkill(SkillId.DummyShot, 16);
    }

    [Fact]
    public void DummyBoltWorksUnarmed()
    {
        AssertProjectileSkill(SkillId.DummyBolt, 14);
    }

    private static ChaseScene ChaseIntoRange(float x, byte stance, int ticks)
    {
        var scene = new CombatWorld();
        var player = scene.AddPlayer(x, 0f);
        scene.Combat.SetStance(player, stance);
        scene.Lock(player, SkillId.BasicAttack);
        scene.Advance(ticks);
        return new ChaseScene(scene, player);
    }

    private readonly record struct ChaseScene(CombatWorld Scene, WorldEntity Player);

    private static void AssertProjectileSkill(int skillId, int damage)
    {
        var scene = new CombatWorld();
        var player = scene.AddPlayer(8f, 0f);
        scene.FaceDummy(player);
        scene.Lock(player, skillId);
        scene.Tick();
        Assert.Single(scene.Shots);
        Assert.Equal(skillId, scene.Shots[0].SkillId);
        scene.Advance(20);
        Assert.Contains(scene.Hits, hit => hit.SkillId == skillId && hit.Damage == damage);
    }

    [Fact]
    public void CooldownRejectsEarlySwing()
    {
        var scene = new CombatWorld();
        var player = scene.AddPlayer(2f, 0f);
        scene.FaceDummy(player);
        scene.Lock(player, SkillId.BasicAttack);
        scene.Tick();
        Assert.Single(scene.Hits);
        scene.Tick();
        Assert.Single(scene.Hits);
    }
}
