using System.Collections.Generic;
using UnityEngine;

public sealed class NamePlateTracker
{
    private readonly Dictionary<int, float> _combatRevealUntil = new Dictionary<int, float>();
    private int? _hoveredId;
    private int? _targetId;

    public void SetHovered(int? entityId)
    {
        _hoveredId = entityId;
    }

    public void SetTarget(int entityId)
    {
        _targetId = entityId;
    }

    public void RevealCombat(int attackerId, int targetId)
    {
        Reveal(attackerId);
        Reveal(targetId);
    }

    public void ClearDeadTarget(int entityId, int hp)
    {
        if (hp > 0)
        {
            return;
        }

        if (_targetId == entityId)
        {
            _targetId = null;
        }
    }

    public void Forget(int entityId)
    {
        _combatRevealUntil.Remove(entityId);
        if (_hoveredId == entityId)
        {
            _hoveredId = null;
        }

        if (_targetId == entityId)
        {
            _targetId = null;
        }
    }

    public void Tick(Dictionary<int, GameObject> entities)
    {
        foreach (var body in entities.Values)
        {
            TickPlate(body);
        }
    }

    private void TickPlate(GameObject body)
    {
        var plate = body.GetComponent<EntityNamePlate>();
        if (plate == null)
        {
            return;
        }

        plate.SetShown(ShouldShow(plate));
    }

    private bool ShouldShow(EntityNamePlate plate)
    {
        return NamePlateRules.Show(plate, IsHovered(plate), IsTargeted(plate), InCombat(plate));
    }

    private bool IsHovered(EntityNamePlate plate)
    {
        return _hoveredId == plate.EntityId;
    }

    private bool IsTargeted(EntityNamePlate plate)
    {
        return _targetId == plate.EntityId;
    }

    private bool InCombat(EntityNamePlate plate)
    {
        if (!_combatRevealUntil.TryGetValue(plate.EntityId, out var until))
        {
            return false;
        }

        return until > Time.time;
    }

    private void Reveal(int entityId)
    {
        _combatRevealUntil[entityId] = Time.time + NamePlateRules.CombatRevealSeconds;
    }
}
