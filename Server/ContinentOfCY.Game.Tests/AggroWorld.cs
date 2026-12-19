using ContinentOfCY.Game;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game.Tests;

internal sealed class AggroWorld
{
    public GameWorld World { get; }
    public AggroService Aggro { get; }
    public WorldEntity Monster { get; }
    public List<CombatEvent> Hits { get; } = new();
    private long _nowMs = 1000;

    public AggroWorld(AggroSetup setup)
    {
        World = new GameWorld(Catalog(setup));
        var grid = new WalkGrid();
        var roam = new RoamService(World, new PathFinder(grid));
        Aggro = new AggroService(World, roam, new CombatSettings(800, 250), new ChasePath(grid, new PathFinder(grid)));
        Monster = World.Find(SpawnLimits.FirstMonsterId)!;
    }

    public WorldEntity AddPlayer(CharacterInfo character)
    {
        return World.AddPlayer(character);
    }

    public void Tick()
    {
        Aggro.Tick(_nowMs, Hits);
        StepMonster();
        _nowMs += 50;
    }

    public void StepMonster()
    {
        if (!MovementTicker.Step(Monster, 0.05f))
        {
            return;
        }

        World.MoveHash(Monster);
    }

    public AggroMode Mode()
    {
        World.TryAggro(Monster.Id, out var aggro);
        return aggro.Mode;
    }

    private static SpawnCatalog Catalog(AggroSetup setup)
    {
        return new SpawnCatalog
        {
            Maps =
            {
                new MapSpawns
                {
                    Id = "test",
                    Spawns =
                    {
                        Spawn(setup)
                    }
                }
            }
        };
    }

    private static SpawnPoint Spawn(AggroSetup setup)
    {
        return new SpawnPoint
        {
            Id = "camp",
            X = setup.MonsterX,
            Z = setup.MonsterZ,
            Count = 1,
            Radius = 0f,
            RoamRadius = 6f,
            Enemy = Enemy(setup)
        };
    }

    private static EnemyAttributes Enemy(AggroSetup setup)
    {
        return new EnemyAttributes
        {
            Name = "Dummy",
            Level = 1,
            MaxHp = 80,
            BaseAttack = setup.BaseAttack,
            DamageRate = 1f,
            AggroRadius = setup.AggroRadius,
            LeashRadius = setup.AggroRadius > 0f ? setup.AggroRadius * 2f : 0f,
            HomeRadius = setup.AggroRadius > 0f ? setup.AggroRadius * 2.5f : 0f
        };
    }
}
