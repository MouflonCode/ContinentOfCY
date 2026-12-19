using System.Collections.Generic;
using ContinentOfCY.Shared.Messages;
using UnityEngine;

public sealed class WorldView : MonoBehaviour
{
    private readonly Dictionary<int, GameObject> _entities = new Dictionary<int, GameObject>();
    private readonly NamePlateTracker _namePlates = new NamePlateTracker();
    private readonly LocalPath _localPath = new LocalPath();
    private readonly List<Vector3> _predictedPath = new List<Vector3>();
    public int LocalPlayerId { get; private set; }
    public NamePlateTracker NamePlates => _namePlates;

    public void SetLocalPlayer(int id)
    {
        LocalPlayerId = id;
    }

    public bool TryGetLocalBody(out Transform body)
    {
        return TryGetBody(LocalPlayerId, out body);
    }

    public bool TryGetBody(int entityId, out Transform body)
    {
        body = null;
        if (!_entities.TryGetValue(entityId, out var entity))
        {
            return false;
        }

        body = entity.transform;
        return true;
    }

    public void Spawn(EntitySpawn spawn)
    {
        if (_entities.ContainsKey(spawn.EntityId))
        {
            Refresh(spawn);
            return;
        }

        var body = GameObject.CreatePrimitive(spawn.Kind == EntityKind.Monster ? PrimitiveType.Cube : PrimitiveType.Capsule);
        body.name = spawn.Name;
        PlaceholderLook.Apply(body, ColorFor(spawn));
        body.AddComponent<EntityMotion>().Snap(new Vector3(spawn.X, 1f, spawn.Z));
        AttachHealth(body, spawn);
        AttachName(body, spawn);
        body.AddComponent<EntityPresence>().Bind(spawn.Hp, ColorFor(spawn));
        _entities[spawn.EntityId] = body;
    }

    private void AttachHealth(GameObject body, EntitySpawn spawn)
    {
        body.AddComponent<EntityHealthBar>().Bind(spawn.Hp, spawn.MaxHp);
    }

    private void AttachName(GameObject body, EntitySpawn spawn)
    {
        var plate = body.AddComponent<EntityNamePlate>();
        plate.Bind(spawn.EntityId, spawn.Name, NamePlateRules.AlwaysVisible(spawn.Kind), true);
        plate.SetAlive(spawn.Hp > 0);
    }

    public void Despawn(int entityId)
    {
        if (!_entities.TryGetValue(entityId, out var body))
        {
            return;
        }

        Destroy(body);
        _entities.Remove(entityId);
        _namePlates.Forget(entityId);
    }

    public void PredictLocalMove(Vector3 destination)
    {
        if (!TryGetMotion(LocalPlayerId, out var motion) || !TryGetLocalBody(out var body))
        {
            return;
        }

        if (_localPath.TryBuild(body.position, destination, _predictedPath))
        {
            motion.PredictPath(_predictedPath);
        }
    }

    public void PredictLocalStop()
    {
        if (TryGetMotion(LocalPlayerId, out var motion))
        {
            motion.PredictStop();
        }
    }

    public void Move(EntityMove move)
    {
        if (TryGetMotion(move.EntityId, out var motion))
        {
            ApplyMove(motion, move);
        }
    }

    private void ApplyMove(EntityMotion motion, EntityMove move)
    {
        var position = new Vector3(move.X, 1f, move.Z);
        if (move.EntityId == LocalPlayerId)
        {
            motion.ApplyLocal(position);
            return;
        }

        motion.ApplyRemote(position);
    }

    private void Update()
    {
        var deltaTime = Time.deltaTime;
        foreach (var body in _entities.Values)
        {
            TickMotion(body, deltaTime);
        }

        _namePlates.Tick(_entities);
    }

    private static void TickMotion(GameObject body, float deltaTime)
    {
        var motion = body.GetComponent<EntityMotion>();
        if (motion != null)
        {
            motion.Tick(deltaTime);
        }
    }

    private bool TryGetMotion(int entityId, out EntityMotion motion)
    {
        motion = null;
        if (!_entities.TryGetValue(entityId, out var body))
        {
            return false;
        }

        motion = body.GetComponent<EntityMotion>();
        return motion != null;
    }

    public void UpdateHp(int entityId, int hp)
    {
        if (!_entities.TryGetValue(entityId, out var body))
        {
            return;
        }

        ApplyHp(body, hp);
        ApplyPresence(body, hp);
        _namePlates.ClearDeadTarget(entityId, hp);
    }

    private static void ApplyPresence(GameObject body, int hp)
    {
        var presence = body.GetComponent<EntityPresence>();
        if (presence != null)
        {
            presence.SetHp(hp);
        }
    }

    private static void ApplyHp(GameObject body, int hp)
    {
        var bar = body.GetComponent<EntityHealthBar>();
        if (bar != null)
        {
            bar.SetHp(hp);
        }

        var plate = body.GetComponent<EntityNamePlate>();
        if (plate != null)
        {
            plate.SetAlive(hp > 0);
        }
    }

    private void Refresh(EntitySpawn spawn)
    {
        if (spawn.EntityId != LocalPlayerId && TryGetMotion(spawn.EntityId, out var motion))
        {
            motion.Snap(new Vector3(spawn.X, 1f, spawn.Z));
        }

        UpdateHp(spawn.EntityId, spawn.Hp);
    }

    public int? FindTarget(Ray ray)
    {
        if (!Physics.Raycast(ray, out var hit))
        {
            return null;
        }

        foreach (var pair in _entities)
        {
            if (OwnsHit(pair.Value, hit.collider.gameObject) && CanTarget(pair.Value))
            {
                return pair.Key;
            }
        }

        return null;
    }

    private static bool OwnsHit(GameObject body, GameObject hit)
    {
        return hit == body || hit.transform.IsChildOf(body.transform);
    }

    private static bool CanTarget(GameObject body)
    {
        var presence = body.GetComponent<EntityPresence>();
        return presence == null || presence.Alive;
    }

    private static Color ColorFor(EntitySpawn spawn)
    {
        if (spawn.Kind == EntityKind.Monster)
        {
            return new Color(0.6f, 0.15f, 0.15f);
        }

        return Color.HSVToRGB(spawn.HairColor / 8f, 0.45f, 0.55f + spawn.Skin * 0.1f);
    }
}
