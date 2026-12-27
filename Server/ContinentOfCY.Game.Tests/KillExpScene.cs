using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game.Tests;

internal sealed class KillExpScene
{
    private readonly GameWorld _world;
    private readonly PresenceService _presence;
    private readonly WorldEntity _dummy;

    public KillExpScene(IExpParties parties)
        : this(parties, 1)
    {
    }

    public KillExpScene(IExpParties parties, int rate)
    {
        _world = new GameWorld(Catalog());
        var grid = new WalkGrid();
        var roam = new RoamService(_world, new PathFinder(grid));
        var aggro = new AggroService(_world, roam, new CombatSettings(800, 250), new ChasePath(grid, new PathFinder(grid)));
        _presence = new PresenceService(
            _world,
            new PresenceSettings(2000, 5000),
            roam,
            aggro,
            new KillExpService(_world, parties, rate));
        _dummy = _world.Find(SpawnLimits.FirstMonsterId)!;
        _dummy.X = 0f;
        _dummy.Z = 0f;
    }

    public static KillGain Award(IExpParties? parties, float mateX)
    {
        var scene = new KillExpScene(parties ?? new ExpPartyBook());
        var killer = scene.Add(1, 0f, 0f);
        var mate = scene.Add(2, mateX, 0f);
        scene.KillDummy(killer.Id);
        return new KillGain(killer.Experience, mate.Experience);
    }

    public WorldEntity Add(int id, float x, float z)
    {
        return _world.AddPlayer(new CharacterInfo { Id = id, Name = "Hero" + id, Level = 1, X = x, Z = z });
    }

    public void KillDummy(int killerId)
    {
        _dummy.Hp = 0;
        _dummy.LastHitPlayerId = killerId;
        _presence.NoteDeath(_dummy, 1000);
    }

    private static SpawnCatalog Catalog()
    {
        return new SpawnCatalog
        {
            Maps =
            {
                new MapSpawns
                {
                    Id = "test",
                    Spawns = { Dummy() }
                }
            }
        };
    }

    private static SpawnPoint Dummy()
    {
        return new SpawnPoint
        {
            Id = "camp",
            X = 0f,
            Z = 0f,
            Count = 1,
            Enemy = new EnemyAttributes { Name = "Dummy", Level = 1, MaxHp = 80 }
        };
    }
}

internal readonly record struct KillGain(long Killer, long Mate);
