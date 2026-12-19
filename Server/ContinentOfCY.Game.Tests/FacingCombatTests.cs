using System;
using ContinentOfCY.Shared.Combat;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class FacingCombatTests
{
    [Fact]
    public void BowDoesNotFireFromTheBack()
    {
        AssertNoShot(ReadyBow(), SkillId.BasicAttack, BackYaw());
    }

    [Fact]
    public void BowDoesNotFireFromTheSide()
    {
        AssertNoShot(ReadyBow(), SkillId.BasicAttack, 0f);
    }

    [Fact]
    public void BowTurnsThenFires()
    {
        var scene = LockSide(ReadyBow(), SkillId.BasicAttack);
        scene.World.Advance(8);
        Assert.Single(scene.World.Shots);
        AssertFacingDummy(scene);
    }

    [Fact]
    public void BoltDoesNotFireFromTheSide()
    {
        AssertNoShot(ReadyMagic(), SkillId.DummyBolt, 0f);
    }

    [Fact]
    public void BeamTurnsThenHits()
    {
        var scene = LockSide(ReadyMagic(), SkillId.DummyBeam);
        scene.World.Tick();
        Assert.Empty(scene.World.Hits);
        scene.World.Advance(8);
        Assert.Contains(scene.World.Hits, hit => hit.SkillId == SkillId.DummyBeam);
    }

    [Fact]
    public void MeleeDoesNotHitFromTheBack()
    {
        AssertNoHit(ReadyMelee(), SkillId.BasicAttack, BackYaw());
    }

    [Fact]
    public void MeleeDoesNotHitFromTheSide()
    {
        AssertNoHit(ReadyMelee(), SkillId.BasicAttack, 0f);
    }

    [Fact]
    public void MeleeTurnsThenHits()
    {
        var scene = LockSide(ReadyMelee(), SkillId.BasicAttack);
        scene.World.Advance(8);
        Assert.Contains(scene.World.Hits, hit => hit.SkillId == SkillId.BasicAttack);
        AssertFacingDummy(scene);
    }

    [Fact]
    public void DummySlashDoesNotHitFromTheSide()
    {
        AssertNoHit(ReadyMelee(), SkillId.DummySlash, 0f);
    }

    [Fact]
    public void FacingConeRejectsSideAim()
    {
        var from = new CombatPoint(8f, 0f);
        var to = new CombatPoint(0f, 0f);
        Assert.False(CombatFacing.IsFacing(new FacingPose(0f, from), to));
        Assert.True(CombatFacing.IsFacing(new FacingPose(CombatFacing.YawToward(from, to), from), to));
        Assert.True(CombatFacing.NeedsFacing(Skill(SkillId.BasicAttack)));
        Assert.True(CombatFacing.NeedsFacing(Skill(SkillId.StandardRanged)));
    }

    private static void AssertNoShot(FacingScene scene, int skillId, float yaw)
    {
        Lock(scene, skillId, yaw);
        scene.World.Tick();
        Assert.Empty(scene.World.Shots);
    }

    private static void AssertNoHit(FacingScene scene, int skillId, float yaw)
    {
        Lock(scene, skillId, yaw);
        scene.World.Tick();
        Assert.Empty(scene.World.Hits);
    }

    private static FacingScene LockSide(FacingScene scene, int skillId)
    {
        Lock(scene, skillId, 0f);
        return scene;
    }

    private static void Lock(FacingScene scene, int skillId, float yaw)
    {
        scene.Player.Yaw = yaw;
        scene.World.Lock(scene.Player, skillId);
    }

    private static void AssertFacingDummy(FacingScene scene)
    {
        Assert.True(CombatFacing.IsFacing(
            new FacingPose(scene.Player.Yaw, Point(scene.Player)),
            Point(scene.World.Dummy)));
    }

    private static CombatPoint Point(WorldEntity entity)
    {
        return new CombatPoint(entity.X, entity.Z);
    }

    private static FacingScene ReadyMelee()
    {
        return Ready(2f, WeaponStance.Unarmed);
    }

    private static FacingScene ReadyBow()
    {
        return Ready(8f, WeaponStance.Bow);
    }

    private static FacingScene ReadyMagic()
    {
        return Ready(8f, WeaponStance.Unarmed);
    }

    private static FacingScene Ready(float x, byte stance)
    {
        var world = new CombatWorld();
        var player = world.AddPlayer(x, 0f);
        world.Combat.SetStance(player, stance);
        return new FacingScene(world, player);
    }

    private static SkillDef Skill(int skillId)
    {
        SkillCatalog.TryGet(skillId, out var skill);
        return skill;
    }

    private static float BackYaw()
    {
        return (float)Math.PI / 2f;
    }

    private readonly record struct FacingScene(CombatWorld World, WorldEntity Player);
}
