using ContinentOfCY.Shared.Messages;
using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class SessionWorldTests
{
    [Fact]
    public void FindByAccount_ReturnsTheLiveSession()
    {
        using var link = LoopbackLink.Open();
        var world = CreateWorld();
        var session = Attach(world, link, 6, 5);

        Assert.Same(session, FindAccount(world, 5));
        Assert.Same(session, world.FindSession(6));
    }

    [Fact]
    public void TryDetach_IgnoresAReplacedSession()
    {
        using var first = LoopbackLink.Open();
        using var second = LoopbackLink.Open();
        var world = CreateWorld();
        var oldSession = Attach(world, first, 6, 5);
        var newSession = Replace(world, second, oldSession.Entity, 5);

        Assert.False(world.TryDetach(oldSession));
        Assert.Same(newSession, world.FindSession(6));
        Assert.True(world.TryDetach(newSession));
        Assert.Null(world.FindSession(6));
        Assert.Equal(0, world.OnlinePlayers);
    }

    [Fact]
    public void FindByAccount_FindsTheOtherCharacterOnTheSameAccount()
    {
        using var link = LoopbackLink.Open();
        var world = CreateWorld();
        Attach(world, link, 6, 5);

        Assert.Equal(6, FindAccount(world, 5)!.Entity.Id);
        Assert.Null(FindAccount(world, 9));
    }

    private static GameSession? FindAccount(GameWorld world, int accountId)
    {
        var sessions = new List<GameSession>();
        world.CopySessions(sessions);
        foreach (var session in sessions)
        {
            if (session.AccountId == accountId)
            {
                return session;
            }
        }

        return null;
    }

    private static GameSession Attach(GameWorld world, LoopbackLink link, int characterId, int accountId)
    {
        var entity = world.AddPlayer(Hero(characterId));
        var session = new GameSession(link.Connection, entity, accountId);
        world.Attach(session);
        return session;
    }

    private static GameSession Replace(GameWorld world, LoopbackLink link, WorldEntity entity, int accountId)
    {
        var session = new GameSession(link.Connection, entity, accountId);
        world.Attach(session);
        return session;
    }

    private static GameWorld CreateWorld()
    {
        return new GameWorld(new SpawnCatalog
        {
            Maps =
            {
                new MapSpawns
                {
                    Id = "test",
                    Spawns = { Dummy() }
                }
            }
        });
    }

    private static CharacterInfo Hero(int id)
    {
        return new CharacterInfo { Id = id, Name = "Hero" + id, X = 0f, Z = 0f };
    }

    private static SpawnPoint Dummy()
    {
        return new SpawnPoint
        {
            Id = "camp",
            X = 4f,
            Z = 4f,
            Count = 1,
            Radius = 0f,
            RoamRadius = 0f,
            Enemy = new EnemyAttributes
            {
                Name = "Dummy",
                Level = 1,
                MaxHp = 80,
                BaseAttack = 8,
                DamageRate = 1f
            }
        };
    }
}
