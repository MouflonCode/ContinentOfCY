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

    public AggroWorld(float monsterX, float monsterZ, int baseAttack = 8)
    {
        World = new GameWorld(Catalog(monsterX, monsterZ, baseAttack));
        var roam = new RoamService(World, new PathFinder(new WalkGrid()));
        Aggro = new AggroService(World, roam, new CombatSettings(800, 250));
        Monster = World.Find(SpawnLimits.FirstMonsterId)!;
    }

    public WorldEntity AddPlayer(int id, float x, float z)
    {
        return World.AddPlayer(new CharacterInfo
        {
            Id = id,
            Name = "Hero",
            X = x,
            Z = z
        });
    }

    public void Tick(long nowMs)
    {
        Aggro.Tick(nowMs, Hits);
        StepMonster();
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

    private static SpawnCatalog Catalog(float x, float z, int baseAttack)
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
                        new SpawnPoint
                        {
                            Id = "camp",
                            X = x,
                            Z = z,
                            Count = 1,
                            Radius = 0f,
                            RoamRadius = 6f,
                            Enemy = new EnemyAttributes
                            {
                                Name = "Dummy",
                                Level = 1,
                                MaxHp = 80,
                                BaseAttack = baseAttack,
                                DamageRate = 1f
                            }
                        }
                    }
                }
            }
        };
    }
}
