using ContinentOfCY.Game;
using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game.Tests;

internal sealed class CombatWorld
{
    public GameWorld World { get; }
    public PlayerCombatService Combat { get; }
    public WorldEntity Dummy { get; }
    public List<CombatEvent> Hits { get; } = new();
    public List<ProjectileEvent> Shots { get; } = new();
    private readonly PlayerMoveService _moves;
    private readonly ProjectileService _projectiles;
    private long _nowMs = 1000;

    public CombatWorld()
        : this(AlwaysHitRoll.Instance)
    {
    }

    public CombatWorld(ICombatRoll roll)
    {
        World = new GameWorld(Catalog());
        var grid = new WalkGrid();
        var roam = new RoamService(World, new PathFinder(grid));
        var settings = new CombatSettings(800, 250);
        var chasePath = new ChasePath(grid, new PathFinder(grid));
        var aggro = new AggroService(World, roam, settings, chasePath);
        var presence = new PresenceService(World, new PresenceSettings(2000, 5000), roam, aggro);
        _projectiles = new ProjectileService(World, presence, aggro, grid, roll);
        var fire = new CombatFire(
            settings,
            presence,
            aggro,
            new CombatDelivery(_projectiles, new LineFire(World, grid, presence, aggro, roll), grid),
            roll);
        Combat = new PlayerCombatService(World, World.Locks, fire, new CombatChase(World, chasePath));
        _moves = new PlayerMoveService(World, new PathFinder(grid));
        Dummy = World.Find(SpawnLimits.FirstMonsterId)!;
    }

    public WorldEntity AddPlayer(float x, float z)
    {
        return World.AddPlayer(Hero(x, z));
    }

    public void PlaceDummy(float x, float z)
    {
        Dummy.X = x;
        Dummy.Z = z;
        Dummy.DestX = x;
        Dummy.DestZ = z;
        Dummy.SpawnX = x;
        Dummy.SpawnZ = z;
        World.MoveHash(Dummy);
    }

    public void Lock(WorldEntity player, int skillId)
    {
        Combat.TryLock(player, new AttackIntent { TargetId = Dummy.Id, SkillId = skillId });
    }

    public bool LockActive(WorldEntity player)
    {
        return World.Locks.TryGet(player, out var combatLock) && combatLock.Active;
    }

    public void FaceDummy(WorldEntity player)
    {
        player.Yaw = CombatFacing.YawToward(new CombatPoint(player.X, player.Z), new CombatPoint(Dummy.X, Dummy.Z));
    }

    public void Tick()
    {
        _moves.Tick();
        Combat.Tick(_nowMs, 0.05f, Hits, Shots);
        StepPlayers();
        _projectiles.Tick(_nowMs, Hits);
        _nowMs += 50;
    }

    public void Advance(int ticks)
    {
        for (var i = 0; i < ticks; i++)
        {
            Tick();
        }
    }

    public long NowMs => _nowMs;

    private void StepPlayers()
    {
        var entities = new List<WorldEntity>();
        World.CopyEntities(entities);
        foreach (var entity in entities)
        {
            StepPlayer(entity);
        }
    }

    private void StepPlayer(WorldEntity entity)
    {
        if (entity.Kind != EntityKind.Player || !MovementTicker.Step(entity, 0.05f))
        {
            return;
        }

        World.MoveHash(entity);
    }

    private static CharacterInfo Hero(float x, float z)
    {
        return new CharacterInfo
        {
            Id = 1,
            Name = "Hero",
            Level = 1,
            X = x,
            Z = z
        };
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
                    Spawns = { Spawn() }
                }
            }
        };
    }

    private static SpawnPoint Spawn()
    {
        return new SpawnPoint
        {
            Id = "camp",
            X = 0f,
            Z = 0f,
            Count = 1,
            Radius = 0f,
            RoamRadius = 0f,
            Enemy = new EnemyAttributes
            {
                Name = "Dummy",
                Level = 1,
                MaxHp = 80,
                BaseAttack = 8,
                DamageRate = 1f,
                AggroRadius = 0f,
                MoveSpeed = 3.5f
            }
        };
    }
}
