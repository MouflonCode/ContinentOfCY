using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class GameWorld
{
    private readonly Dictionary<int, WorldEntity> _entities = new();
    private readonly Dictionary<int, GameSession> _sessions = new();
    private readonly Dictionary<int, RoamState> _roams = new();
    private readonly Dictionary<int, AggroState> _aggros = new();
    private readonly SpatialHash _hash = new(Interest.Radius);
    private readonly object _gate = new();

    public PlayerMoveBook Moves { get; } = new();
    public CombatLockBook Locks { get; } = new();
    public float MaxAggroRadius { get; private set; }

    public GameWorld(SpawnCatalog catalog)
    {
        AddEnemies(EnemySpawner.CreateLive(catalog));
    }

    public WorldEntity AddPlayer(CharacterInfo character)
    {
        lock (_gate)
        {
            var entity = CreatePlayer(character);
            _entities[entity.Id] = entity;
            Moves.Add(entity);
            Locks.Add(entity);
            _hash.Upsert(entity);
            return entity;
        }
    }

    public void Attach(GameSession session)
    {
        lock (_gate)
        {
            _sessions[session.Entity.Id] = session;
        }
    }

    public void RemovePlayer(int entityId)
    {
        lock (_gate)
        {
            DropIdLocked(entityId);
        }
    }

    public bool TryDetach(GameSession session)
    {
        lock (_gate)
        {
            if (!OwnsLocked(session))
            {
                return false;
            }

            DropLocked(session.Entity);
            return true;
        }
    }

    public void MoveHash(WorldEntity entity)
    {
        lock (_gate)
        {
            Place(entity);
        }
    }

    public void Hide(WorldEntity entity)
    {
        lock (_gate)
        {
            _hash.Remove(entity);
        }
    }

    public void Show(WorldEntity entity)
    {
        lock (_gate)
        {
            Place(entity);
        }
    }

    public void CopyEntities(List<WorldEntity> into)
    {
        lock (_gate)
        {
            into.Clear();
            into.AddRange(_entities.Values);
        }
    }

    public void CopySessions(List<GameSession> into)
    {
        lock (_gate)
        {
            into.Clear();
            into.AddRange(_sessions.Values);
        }
    }

    public void QueryNearby(WorldEntity viewer, float radius, List<int> into)
    {
        lock (_gate)
        {
            _hash.Query(viewer, radius, into);
        }
    }

    public void QueryAt(Waypoint origin, float radius, List<int> into)
    {
        lock (_gate)
        {
            _hash.QueryAt(origin, radius, into);
        }
    }

    public WorldEntity? Find(int id)
    {
        lock (_gate)
        {
            return _entities.TryGetValue(id, out var entity) ? entity : null;
        }
    }

    public GameSession? FindSession(int entityId)
    {
        lock (_gate)
        {
            return _sessions.TryGetValue(entityId, out var session) ? session : null;
        }
    }

    public bool TryRoam(int entityId, out RoamState roam)
    {
        lock (_gate)
        {
            return _roams.TryGetValue(entityId, out roam!);
        }
    }

    public bool TryAggro(int entityId, out AggroState aggro)
    {
        lock (_gate)
        {
            return _aggros.TryGetValue(entityId, out aggro!);
        }
    }

    public int OnlinePlayers
    {
        get
        {
            lock (_gate)
            {
                return _sessions.Count;
            }
        }
    }

    private bool OwnsLocked(GameSession session)
    {
        return _sessions.TryGetValue(session.Entity.Id, out var live) && ReferenceEquals(live, session);
    }

    private void DropIdLocked(int entityId)
    {
        if (_entities.TryGetValue(entityId, out var leaving))
        {
            DropLocked(leaving);
            return;
        }

        _sessions.Remove(entityId);
        _entities.Remove(entityId);
    }

    private void DropLocked(WorldEntity leaving)
    {
        DropEntityLocked(leaving);
        _sessions.Remove(leaving.Id);
        _entities.Remove(leaving.Id);
    }

    private void DropEntityLocked(WorldEntity leaving)
    {
        _hash.Remove(leaving);
        Moves.Remove(leaving);
        Locks.Remove(leaving);
    }

    private void AddEnemies(List<WorldEntity> enemies)
    {
        foreach (var enemy in enemies)
        {
            _entities[enemy.Id] = enemy;
            _hash.Upsert(enemy);
            _roams[enemy.Id] = NewRoam(enemy);
            _aggros[enemy.Id] = new AggroState();
            MaxAggroRadius = Math.Max(MaxAggroRadius, enemy.AggroRadius);
        }
    }

    private void Place(WorldEntity entity)
    {
        if (!entity.Present)
        {
            _hash.Remove(entity);
            return;
        }

        _hash.Upsert(entity);
    }

    private static WorldEntity CreatePlayer(CharacterInfo character)
    {
        var open = OpenSpawn(character);
        return new WorldEntity
        {
            Id = character.Id,
            CharacterId = character.Id,
            Kind = EntityKind.Player,
            Name = character.Name,
            X = open.X,
            Z = open.Z,
            DestX = open.X,
            DestZ = open.Z,
            SpawnX = open.X,
            SpawnZ = open.Z,
            Hp = 100,
            MaxHp = 100,
            MoveSpeed = MovementTicker.Speed,
            Present = true,
            Gender = character.Gender,
            Skin = character.Skin,
            EyeColor = character.EyeColor,
            HairColor = character.HairColor,
            HairStyle = character.HairStyle
        };
    }

    private static RoamState NewRoam(WorldEntity enemy)
    {
        return new RoamState { NextThinkMs = RoamClock.FirstThinkMs(enemy.Id) };
    }

    private static Waypoint OpenSpawn(CharacterInfo character)
    {
        var grid = new WalkGrid();
        if (GridOpen.TryNearest(grid, character.X, character.Z, out var open))
        {
            return open;
        }

        throw new SpawnConfigException("Player spawn has no nearby walkable cell.");
    }
}
