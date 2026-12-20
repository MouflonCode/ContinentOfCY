using System.Collections.Generic;
using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;
using UnityEngine;

public sealed class WorldView : MonoBehaviour
{
    private readonly Dictionary<int, GameObject> _entities = new Dictionary<int, GameObject>();
    private readonly NamePlateTracker _namePlates = new NamePlateTracker();
    private readonly LocalPath _localPath = new LocalPath();
    private readonly LocalChase _localChase = new LocalChase();
    private readonly List<Vector3> _predictedPath = new List<Vector3>();
    public int LocalPlayerId { get; private set; }
    public NamePlateTracker NamePlates => _namePlates;
    private WorldLookView _look;
    public WorldLookView Look => _look ?? (_look = new WorldLookView(_entities));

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
        if (!TryGetEntity(entityId, out var entity))
        {
            return false;
        }

        body = entity.transform;
        return true;
    }

    public bool IsLivingTarget(int entityId)
    {
        return TryGetBody(entityId, out var body) && IsAlive(body.gameObject);
    }

    public bool IsLocalAlive()
    {
        return IsLivingTarget(LocalPlayerId);
    }

    public bool TryGetVisual(int entityId, out Transform visual)
    {
        return Look.TryGetVisual(entityId, out visual);
    }

    public void Spawn(EntitySpawn spawn)
    {
        if (_entities.ContainsKey(spawn.EntityId))
        {
            Refresh(spawn);
            return;
        }

        _entities[spawn.EntityId] = WorldEntityFactory.Create(spawn);
    }

    public void PredictLocalChase(CombatLock combatLock)
    {
        if (!CanChase(combatLock, out var self, out var target))
        {
            PredictLocalStop();
            return;
        }

        ChaseOrStop(self, target, combatLock);
    }

    private bool CanChase(CombatLock combatLock, out Transform self, out Transform target)
    {
        self = null;
        target = null;
        if (!combatLock.Active || !TryGetLocalBody(out self))
        {
            ClearLocalLook();
            return false;
        }

        return TryGetBody(combatLock.TargetId, out target) && IsAlive(target.gameObject);
    }

    private static bool IsAlive(GameObject entity)
    {
        var presence = entity.GetComponent<EntityPresence>();
        return presence == null || presence.Alive;
    }

    private void ChaseOrStop(Transform self, Transform target, CombatLock combatLock)
    {
        if (!SkillCatalog.TryGet(combatLock.SkillId, out var skill))
        {
            PredictLocalHold();
            ClearLocalLook();
            return;
        }

        var holding = PredictChase(self.position, target.position, skill);
        FaceLock(target.position, skill, holding);
    }

    private void FaceLock(Vector3 target, SkillDef skill, bool holding)
    {
        if (!TryGetMotion(LocalPlayerId, out var motion))
        {
            return;
        }

        if (holding && CombatFacing.NeedsFacing(skill))
        {
            motion.LookAt(target);
            return;
        }

        motion.ClearLook();
    }

    private bool PredictChase(Vector3 self, Vector3 target, SkillDef skill)
    {
        var query = new LocalChaseQuery(self, target, skill);
        if (!_localChase.TryPredict(query, _predictedPath))
        {
            PredictLocalHold();
            return true;
        }

        ApplyChase(query);
        return query.HoldStill;
    }

    private void ApplyChase(LocalChaseQuery query)
    {
        if (query.HoldStill)
        {
            PredictLocalHold();
            return;
        }

        if (query.Direct)
        {
            PredictLocalDirect(query.Goal);
            return;
        }

        PredictLocalChasePath(_predictedPath);
    }

    public void Despawn(int entityId)
    {
        if (!TryGetEntity(entityId, out var body))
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

    public void PredictLocalDirect(Vector3 destination)
    {
        if (TryGetMotion(LocalPlayerId, out var motion))
        {
            motion.PredictDirect(destination);
        }
    }

    public void PredictLocalChasePath(List<Vector3> path)
    {
        if (TryGetMotion(LocalPlayerId, out var motion))
        {
            motion.PredictChasePath(path);
        }
    }

    public void PredictLocalHold()
    {
        if (TryGetMotion(LocalPlayerId, out var motion))
        {
            motion.PredictHold();
        }
    }

    public void PredictLocalStop()
    {
        if (TryGetMotion(LocalPlayerId, out var motion))
        {
            motion.PredictStop();
            motion.ClearLook();
        }
    }

    private void ClearLocalLook()
    {
        if (TryGetMotion(LocalPlayerId, out var motion))
        {
            motion.ClearLook();
        }
    }

    public void EndLocalGuard()
    {
        if (TryGetMotion(LocalPlayerId, out var motion))
        {
            motion.EndLocalGuard();
            motion.ClearLook();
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

        motion.ApplyRemote(position, new FacingYaw(move.Yaw));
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
            motion.Tick(new FrameDelta(deltaTime));
        }
    }

    private bool TryGetMotion(int entityId, out EntityMotion motion)
    {
        motion = null;
        if (!TryGetEntity(entityId, out var body))
        {
            return false;
        }

        motion = body.GetComponent<EntityMotion>();
        return motion != null;
    }

    public void UpdateHp(int entityId, int hp)
    {
        if (!TryGetEntity(entityId, out var body))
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
        SnapOrBlend(spawn);
        UpdateHp(spawn.EntityId, spawn.Hp);
        if (TryGetEntity(spawn.EntityId, out var body))
        {
            WorldEntityFactory.Refresh(body, spawn);
        }
    }

    private void SnapOrBlend(EntitySpawn spawn)
    {
        if (!TryGetMotion(spawn.EntityId, out var motion))
        {
            return;
        }

        var position = new Vector3(spawn.X, 1f, spawn.Z);
        if (spawn.EntityId == LocalPlayerId)
        {
            motion.Snap(position, new FacingYaw(spawn.Yaw));
            return;
        }

        motion.ApplyRemote(position, new FacingYaw(spawn.Yaw));
    }

    public int? FindTarget(Ray ray)
    {
        return TargetPicker.Find(ray, LocalPlayerId);
    }

    private bool TryGetEntity(int entityId, out GameObject entity)
    {
        return _entities.TryGetValue(entityId, out entity);
    }
}
