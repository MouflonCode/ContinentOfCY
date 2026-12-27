using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class KillExpTests
{
    [Fact]
    public void SoloKillAwardsTheKiller()
    {
        var scene = new CombatWorld();
        var player = scene.AddPlayer(2f, 0f);
        scene.PlaceDummy(0f, 0f);
        scene.Dummy.Hp = 1;
        scene.FaceDummy(player);
        scene.Lock(player, SkillId.BasicAttack);
        scene.Tick();
        Assert.Equal(0, scene.Dummy.Hp);
        Assert.Equal(8, player.Experience);
        Assert.Equal(1, player.Level);
    }

    [Fact]
    public void NearbyPlayerWithoutAPartyGetsNothing()
    {
        var gain = KillExpScene.Award(null, 1f);
        Assert.Equal(8, gain.Killer);
        Assert.Equal(0, gain.Mate);
    }

    [Fact]
    public void PartyMembersInRangeShareTheKill()
    {
        var gain = KillExpScene.Award(new StubParties(1, 2), 1f);
        Assert.Equal(6, gain.Killer);
        Assert.Equal(6, gain.Mate);
    }

    [Fact]
    public void PartyMemberOutOfRangeGetsNothing()
    {
        var gain = KillExpScene.Award(new StubParties(1, 2), 40f);
        Assert.Equal(8, gain.Killer);
        Assert.Equal(0, gain.Mate);
    }

    [Fact]
    public void ServerExpRateMultipliesTheKillAward()
    {
        var scene = new KillExpScene(new ExpPartyBook(), 10);
        var killer = scene.Add(1, 0f, 0f);
        scene.KillDummy(killer.Id);
        Assert.Equal(80, killer.Experience);
        Assert.Equal(1, killer.Level);
    }

    [Fact]
    public void EnoughExperienceRaisesTheLevel()
    {
        var player = new WorldEntity { Id = 1, Kind = EntityKind.Player, Level = 1, Hp = 40, MaxHp = 100 };
        var gain = CharacterProgress.Add(player, 100);
        Assert.True(gain.Leveled);
        Assert.Equal(2, player.Level);
        Assert.Equal(0, player.Experience);
        Assert.Equal(100, player.Hp);
    }
}
