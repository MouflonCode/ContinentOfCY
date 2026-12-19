using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class GameWorld
{
    private readonly Dictionary<int, WorldEntity> _entities = new();
    private readonly Dictionary<int, GameSession> _sessions = new();
    private readonly object _gate = new();

    public GameWorld(SpawnCatalog catalog)
    {
        AddEnemies(EnemySpawner.CreateLive(catalog));
    }

    public WorldEntity AddPlayer(CharacterInfo character)
    {
        lock (_gate)
        {
            var entity = new WorldEntity
            {
                Id = character.Id,
                CharacterId = character.Id,
                Kind = EntityKind.Player,
                Name = character.Name,
                X = character.X,
                Z = character.Z,
                DestX = character.X,
                DestZ = character.Z,
                SpawnX = character.X,
                SpawnZ = character.Z,
                Hp = 100,
                MaxHp = 100,
                Present = true,
                Gender = character.Gender,
                Skin = character.Skin,
                EyeColor = character.EyeColor,
                HairColor = character.HairColor
            };
            _entities[entity.Id] = entity;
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
            _sessions.Remove(entityId);
            _entities.Remove(entityId);
        }
    }

    public void SetDestination(int entityId, float x, float z)
    {
        lock (_gate)
        {
            if (_entities.TryGetValue(entityId, out var entity))
            {
                entity.DestX = x;
                entity.DestZ = z;
            }
        }
    }

    public List<WorldEntity> Snapshot()
    {
        lock (_gate)
        {
            return _entities.Values.ToList();
        }
    }

    public List<GameSession> Sessions()
    {
        lock (_gate)
        {
            return _sessions.Values.ToList();
        }
    }

    public WorldEntity? Find(int id)
    {
        lock (_gate)
        {
            return _entities.TryGetValue(id, out var entity) ? entity : null;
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

    private void AddEnemies(List<WorldEntity> enemies)
    {
        foreach (var enemy in enemies)
        {
            _entities[enemy.Id] = enemy;
        }
    }
}
