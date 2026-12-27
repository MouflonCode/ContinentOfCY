using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;
using ContinentOfCY.Shared.World;

namespace ContinentOfCY.Game;

public sealed class GameWorld
{
    private readonly Dictionary<int, WorldEntity> _entities = new();
    private readonly Dictionary<int, GameSession> _sessions = new();
    private readonly Dictionary<int, RoamState> _roams = new();
    private readonly Dictionary<int, AggroState> _aggros = new();
    private readonly SpatialHash _hash = new(Interest.CellSize);
    private readonly List<HashShift> _shifts = new();
    private readonly List<int> _moved = new();
    private readonly object _gate = new();
    private int _nextMonsterId = SpawnLimits.FirstMonsterId;

    public PlayerMoveBook Moves { get; } = new();
    public CombatLockBook Locks { get; } = new();
    public float MaxAggroRadius { get; private set; }

    public GameWorld(SpawnCatalog catalog)
    {
        AddLiveEnemies(catalog);
    }

    public WorldEntity AddPlayer(CharacterInfo character)
    {
        lock (_gate)
        {
            var entity = CreatePlayer(character);
            _entities[entity.Id] = entity;
            Moves.Add(entity);
            Locks.Add(entity);
            NoteShift(_hash.Upsert(entity));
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
            NoteMove(entity);
        }
    }

    public void Hide(WorldEntity entity)
    {
        lock (_gate)
        {
            NoteShift(_hash.Remove(entity));
        }
    }

    public void Show(WorldEntity entity)
    {
        lock (_gate)
        {
            NoteShift(Place(entity));
        }
    }

    public void DrainAoi(List<HashShift> shifts, List<int> moved)
    {
        lock (_gate)
        {
            CopyDrain(shifts, moved);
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

    public void RunAoiTick(Action tick)
    {
        lock (_gate)
        {
            tick();
        }
    }

    public void QueryAtTick(Waypoint origin, float radius, List<int> into)
    {
        _hash.QueryAt(origin, radius, into);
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

    public void CopyMonsterIds(List<int> into)
    {
        lock (_gate)
        {
            CopyMonsterIdsLocked(into);
        }
    }

    public void DropMonster(int entityId)
    {
        lock (_gate)
        {
            DropMonsterLocked(entityId);
        }
    }

    public void AddLiveEnemies(SpawnCatalog catalog)
    {
        lock (_gate)
        {
            AddLiveLocked(catalog);
        }
    }

    public void RecountMaxAggro()
    {
        lock (_gate)
        {
            RecountAggroLocked();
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
        NoteShift(_hash.Remove(leaving));
        Moves.Remove(leaving);
        Locks.Remove(leaving);
    }

    private void AddLiveLocked(SpawnCatalog catalog)
    {
        var enemies = EnemySpawner.CreateLive(catalog, _nextMonsterId);
        AddEnemies(enemies);
        RememberNextMonster(enemies);
    }

    private void AddEnemies(List<WorldEntity> enemies)
    {
        foreach (var enemy in enemies)
        {
            _entities[enemy.Id] = enemy;
            NoteShift(_hash.Upsert(enemy));
            _roams[enemy.Id] = NewRoam(enemy);
            _aggros[enemy.Id] = new AggroState();
            MaxAggroRadius = Math.Max(MaxAggroRadius, enemy.AggroRadius);
        }
    }

    private void RememberNextMonster(List<WorldEntity> enemies)
    {
        if (enemies.Count == 0)
        {
            return;
        }

        _nextMonsterId = enemies[^1].Id + 1;
    }

    private void CopyMonsterIdsLocked(List<int> into)
    {
        into.Clear();
        foreach (var entity in _entities.Values)
        {
            AddMonsterId(into, entity);
        }
    }

    private static void AddMonsterId(List<int> into, WorldEntity entity)
    {
        if (entity.Kind == EntityKind.Monster)
        {
            into.Add(entity.Id);
        }
    }

    private void DropMonsterLocked(int entityId)
    {
        if (!TryMonsterLocked(entityId, out var monster))
        {
            return;
        }

        NoteShift(_hash.Remove(monster));
        _roams.Remove(entityId);
        _aggros.Remove(entityId);
        _entities.Remove(entityId);
    }

    private bool TryMonsterLocked(int entityId, out WorldEntity monster)
    {
        monster = null!;
        return _entities.TryGetValue(entityId, out monster!) && monster.Kind == EntityKind.Monster;
    }

    private void RecountAggroLocked()
    {
        MaxAggroRadius = 0f;
        foreach (var entity in _entities.Values)
        {
            RaiseAggro(entity);
        }
    }

    private void RaiseAggro(WorldEntity entity)
    {
        if (entity.Kind == EntityKind.Monster)
        {
            MaxAggroRadius = Math.Max(MaxAggroRadius, entity.AggroRadius);
        }
    }

    private HashShift Place(WorldEntity entity)
    {
        if (!entity.Present)
        {
            return _hash.Remove(entity);
        }

        return _hash.MoveHash(entity);
    }

    private void NoteMove(WorldEntity entity)
    {
        var shift = Place(entity);
        if (shift.Quiet)
        {
            NoteStepped(entity.Id);
            return;
        }

        NoteShift(shift);
    }

    private void NoteShift(HashShift shift)
    {
        if (!shift.Quiet)
        {
            _shifts.Add(shift);
        }
    }

    private void NoteStepped(int entityId)
    {
        _moved.Add(entityId);
    }

    private void CopyDrain(List<HashShift> shifts, List<int> moved)
    {
        shifts.Clear();
        moved.Clear();
        shifts.AddRange(_shifts);
        moved.AddRange(_moved);
        _shifts.Clear();
        _moved.Clear();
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
            Level = character.Level < 1 ? 1 : character.Level,
            Experience = character.Experience < 0 ? 0 : character.Experience,
            AttackRate = PlayerCombatRates.DefaultAttackRate,
            MoveSpeed = PlayerGait.WalkSpeed,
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
