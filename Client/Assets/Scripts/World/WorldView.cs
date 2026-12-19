using System.Collections.Generic;
using ContinentOfCY.Shared.Messages;
using UnityEngine;

public sealed class WorldView : MonoBehaviour
{
    private readonly Dictionary<int, GameObject> _entities = new Dictionary<int, GameObject>();
    public int LocalPlayerId { get; private set; }

    public void SetLocalPlayer(int id)
    {
        LocalPlayerId = id;
    }

    public bool TryGetLocalBody(out Transform body)
    {
        body = null;
        if (!_entities.TryGetValue(LocalPlayerId, out var entity))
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
            UpdateHp(spawn.EntityId, spawn.Hp);
            return;
        }

        var body = GameObject.CreatePrimitive(spawn.Kind == EntityKind.Monster ? PrimitiveType.Cube : PrimitiveType.Capsule);
        body.name = spawn.Name;
        body.transform.position = new Vector3(spawn.X, 1f, spawn.Z);
        PlaceholderLook.Apply(body, ColorFor(spawn));
        _entities[spawn.EntityId] = body;
    }

    public void Despawn(int entityId)
    {
        if (!_entities.TryGetValue(entityId, out var body))
        {
            return;
        }

        Destroy(body);
        _entities.Remove(entityId);
    }

    public void Move(EntityMove move)
    {
        if (_entities.TryGetValue(move.EntityId, out var body))
        {
            body.transform.position = new Vector3(move.X, 1f, move.Z);
        }
    }

    public void UpdateHp(int entityId, int hp)
    {
        if (_entities.TryGetValue(entityId, out var body) && hp <= 0)
        {
            body.transform.localScale = new Vector3(1f, 0.3f, 1f);
        }
    }

    public int? FindTarget(Ray ray)
    {
        if (!Physics.Raycast(ray, out var hit))
        {
            return null;
        }

        foreach (var pair in _entities)
        {
            if (pair.Value == hit.collider.gameObject)
            {
                return pair.Key;
            }
        }

        return null;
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
