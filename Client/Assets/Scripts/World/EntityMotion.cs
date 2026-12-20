using System.Collections.Generic;
using ContinentOfCY.Shared.World;
using UnityEngine;

public sealed class EntityMotion : MonoBehaviour
{
    private const float Height = 1f;
    private const float ArriveDistance = 0.05f;
    private const float IdleIgnoreDistance = 0.45f;
    private const float SnapDistance = 2.5f;
    private const float TurnSpeed = 14f;
    private const float MinBlendSeconds = 0.04f;
    private const float MaxBlendSeconds = 0.20f;
    private const float DefaultBlendSeconds = 0.05f;
    private const float IdleBlendSeconds = 0.16f;
    private const float MaxCoastSeconds = 0.08f;
    private const float SettleSeconds = 0.25f;
    private const float MaxCoastSpeed = 10f;
    private const float TravelDistance = 0.01f;

    private Vector3 _blendFrom;
    private Vector3 _blendTo;
    private readonly List<Vector3> _path = new List<Vector3>();
    private Vector3 _destination;
    private Vector3 _serverPosition;
    private int _pathIndex;
    private float _blendElapsed;
    private float _blendDuration = DefaultBlendSeconds;
    private float _lastServerTime;
    private bool _predicting;
    private bool _hasDestination;
    private bool _guardLocal;
    private bool _useServerYaw;
    private bool _hasLookTarget;
    private FacingYaw _serverYaw;
    private Vector3 _lookTarget;
    private Vector3 _coastVelocity;
    private float _coastLeft;
    private float _settleLeft;
    private bool _settling;
    private readonly PlayerGaitClock _gait = new PlayerGaitClock();
    public bool Traveling { get; private set; }

    public void Snap(Vector3 position)
    {
        Snap(position, new FacingYaw(0f));
    }

    public void Snap(Vector3 position, FacingYaw yaw)
    {
        var grounded = Ground(position);
        transform.position = grounded;
        EntityFacing.Snap(transform, yaw.Radians);
        _serverYaw = yaw;
        _blendFrom = grounded;
        _blendTo = grounded;
        _serverPosition = grounded;
        _blendElapsed = _blendDuration;
        ClearPath();
        ClearLook();
        ClearCoast();
        ClearSettle();
        RestGait();
        _guardLocal = false;
    }

    public void ApplyRemote(Vector3 position, FacingYaw yaw)
    {
        _useServerYaw = true;
        _serverYaw = yaw;
        var grounded = Ground(position);
        var previous = _serverPosition;
        RememberCoast(grounded);
        BeginBlend(grounded);
        ClearCoastIfSlow(previous, grounded);
    }

    public void ApplyLocal(Vector3 position)
    {
        _serverPosition = Ground(position);
        if (_predicting || _guardLocal)
        {
            CorrectIfFar(_serverPosition);
            FinishSettleIfClose();
            return;
        }

        CorrectIdle(_serverPosition);
    }

    public void PredictPath(List<Vector3> path)
    {
        _guardLocal = false;
        ClearSettle();
        _path.Clear();
        _path.AddRange(path);
        _pathIndex = 0;
        _hasDestination = _path.Count > 0;
        _predicting = _hasDestination;
        if (_hasDestination)
        {
            _destination = Ground(_path[_path.Count - 1]);
        }
    }

    public void PredictDirect(Vector3 destination)
    {
        _guardLocal = true;
        ClearSettle();
        _path.Clear();
        _path.Add(Ground(destination));
        _pathIndex = 0;
        _hasDestination = true;
        _predicting = true;
        _destination = Ground(destination);
    }

    public void PredictChasePath(List<Vector3> path)
    {
        _guardLocal = true;
        ClearSettle();
        _path.Clear();
        _path.AddRange(path);
        _pathIndex = 0;
        _hasDestination = _path.Count > 0;
        _predicting = _hasDestination;
        if (_hasDestination)
        {
            _destination = Ground(_path[0]);
        }
    }

    public void PredictHold()
    {
        ClearPath();
        ClearSettle();
        _guardLocal = true;
    }

    public void PredictStop()
    {
        ClearPath();
        _guardLocal = true;
        _settling = true;
        _settleLeft = SettleSeconds;
    }

    public void EndLocalGuard()
    {
        _guardLocal = false;
        ClearSettle();
    }

    public void LookAt(Vector3 target)
    {
        _lookTarget = target;
        _hasLookTarget = true;
    }

    public void ClearLook()
    {
        _hasLookTarget = false;
    }

    public void Tick(FrameDelta delta)
    {
        var before = transform.position;
        if (_predicting)
        {
            PredictStep(delta);
        }
        else
        {
            BlendStep(delta);
            CoastStep(delta);
            RestGait();
        }

        TickSettle(delta);
        FaceCombatOrRemote(delta);
        Traveling = HorizontalDistance(before, transform.position) > TravelDistance;
        if (!Traveling)
        {
            RestGait();
        }
    }

    private void CorrectIfFar(Vector3 target)
    {
        if (HorizontalDistance(transform.position, target) <= SnapDistance)
        {
            return;
        }

        transform.position = target;
        CatchUpPath();
    }

    private void CatchUpPath()
    {
        if (_path.Count == 0)
        {
            return;
        }

        _pathIndex = ClosestRemainingWaypoint();
        AdvanceArrived();
    }

    private int ClosestRemainingWaypoint()
    {
        var best = _pathIndex;
        var bestDistance = float.MaxValue;
        for (var i = _pathIndex; i < _path.Count; i++)
        {
            var distance = HorizontalDistance(transform.position, _path[i]);
            if (distance >= bestDistance)
            {
                continue;
            }

            bestDistance = distance;
            best = i;
        }

        return best;
    }

    private void CorrectIdle(Vector3 target)
    {
        var error = HorizontalDistance(transform.position, target);
        if (error <= IdleIgnoreDistance)
        {
            return;
        }

        if (error > SnapDistance)
        {
            Snap(target);
            return;
        }

        BeginBlend(target);
        _blendDuration = Mathf.Max(_blendDuration, IdleBlendSeconds);
    }

    private void BeginBlend(Vector3 target)
    {
        _serverPosition = target;
        _blendFrom = transform.position;
        _blendTo = target;
        _blendDuration = NextBlendDuration();
        _blendElapsed = 0f;
        _lastServerTime = Time.time;
    }

    private float NextBlendDuration()
    {
        if (_lastServerTime <= 0f)
        {
            return DefaultBlendSeconds;
        }

        return Mathf.Clamp(Time.time - _lastServerTime, MinBlendSeconds, MaxBlendSeconds);
    }

    private void PredictStep(FrameDelta delta)
    {
        if (!_hasDestination)
        {
            _predicting = false;
            return;
        }

        AdvanceArrived();
        if (!_hasDestination)
        {
            _predicting = false;
            return;
        }

        MoveToward(_destination, delta, GaitSpeed(delta));
        if (HorizontalDistance(transform.position, _destination) > ArriveDistance)
        {
            return;
        }

        transform.position = _destination;
        AdvanceArrived();
        if (_hasDestination)
        {
            return;
        }

        if (HorizontalDistance(_serverPosition, _destination) <= ArriveDistance)
        {
            _predicting = false;
        }
    }

    private void AdvanceArrived()
    {
        while (_pathIndex < _path.Count && HorizontalDistance(transform.position, _path[_pathIndex]) <= ArriveDistance)
        {
            _pathIndex++;
        }

        if (_pathIndex >= _path.Count)
        {
            _hasDestination = WaitingForServer();
            return;
        }

        _destination = Ground(_path[_pathIndex]);
        _hasDestination = true;
    }

    private bool WaitingForServer()
    {
        return _predicting && HorizontalDistance(_serverPosition, _destination) > ArriveDistance;
    }

    private void ClearPath()
    {
        _path.Clear();
        _pathIndex = 0;
        _predicting = false;
        _hasDestination = false;
    }

    private void BlendStep(FrameDelta delta)
    {
        if (_blendElapsed >= _blendDuration)
        {
            return;
        }

        _blendElapsed += delta.Seconds;
        var t = Mathf.Clamp01(_blendElapsed / _blendDuration);
        var next = Vector3.Lerp(_blendFrom, _blendTo, t);
        if (!_useServerYaw)
        {
            Face(next - transform.position, delta);
        }

        transform.position = next;
    }

    private void CoastStep(FrameDelta delta)
    {
        if (!CanCoast())
        {
            return;
        }

        _coastLeft -= delta.Seconds;
        transform.position += _coastVelocity * delta.Seconds;
    }

    private bool CanCoast()
    {
        return _useServerYaw && _blendElapsed >= _blendDuration && _coastLeft > 0f;
    }

    private void RememberCoast(Vector3 target)
    {
        _coastVelocity = CoastVelocity(target, new FrameDelta(NextBlendDuration()));
        _coastLeft = MaxCoastSeconds;
    }

    private void ClearCoastIfSlow(Vector3 previous, Vector3 target)
    {
        if (HorizontalDistance(previous, target) <= IdleIgnoreDistance)
        {
            ClearCoast();
        }
    }

    private Vector3 CoastVelocity(Vector3 target, FrameDelta interval)
    {
        if (interval.Seconds <= 0.001f)
        {
            return Vector3.zero;
        }

        return ClampCoast((target - _serverPosition) / interval.Seconds);
    }

    private static Vector3 ClampCoast(Vector3 velocity)
    {
        velocity.y = 0f;
        var speed = velocity.magnitude;
        if (speed <= MaxCoastSpeed)
        {
            return velocity;
        }

        return velocity / speed * MaxCoastSpeed;
    }

    private void ClearCoast()
    {
        _coastVelocity = Vector3.zero;
        _coastLeft = 0f;
    }

    private void TickSettle(FrameDelta delta)
    {
        if (!_settling)
        {
            return;
        }

        _settleLeft -= delta.Seconds;
        if (_settleLeft <= 0f)
        {
            FinishSettle();
        }
    }

    private void FinishSettleIfClose()
    {
        if (_settling && HorizontalDistance(transform.position, _serverPosition) <= IdleIgnoreDistance)
        {
            FinishSettle();
        }
    }

    private void FinishSettle()
    {
        ClearSettle();
        _guardLocal = false;
        CorrectIdle(_serverPosition);
    }

    private void ClearSettle()
    {
        _settling = false;
        _settleLeft = 0f;
    }

    private float GaitSpeed(FrameDelta delta)
    {
        var position = transform.position;
        return _gait.Advance(position.x, position.z, delta.Seconds);
    }

    private void RestGait()
    {
        _gait.Rest();
    }

    private void MoveToward(Vector3 destination, FrameDelta delta, float speed)
    {
        var offset = destination - transform.position;
        offset.y = 0f;
        var distance = offset.magnitude;
        if (distance <= ArriveDistance)
        {
            return;
        }

        var step = Mathf.Min(distance, speed * delta.Seconds);
        var next = transform.position + offset / distance * step;
        Face(offset, delta);
        transform.position = next;
    }

    private void FaceCombatOrRemote(FrameDelta delta)
    {
        var blend = TurnBlend(delta);
        if (_hasLookTarget)
        {
            EntityFacing.Look(transform, _lookTarget, blend);
            return;
        }

        if (_useServerYaw && !_predicting)
        {
            EntityFacing.Turn(transform, _serverYaw.Radians, blend);
        }
    }

    private void Face(Vector3 direction, FrameDelta delta)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f)
        {
            return;
        }

        var look = Quaternion.LookRotation(direction.normalized, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, TurnBlend(delta));
    }

    private static float TurnBlend(FrameDelta delta)
    {
        return 1f - Mathf.Exp(-TurnSpeed * delta.Seconds);
    }

    private static Vector3 Ground(Vector3 position)
    {
        return new Vector3(position.x, Height, position.z);
    }

    private static float HorizontalDistance(Vector3 a, Vector3 b)
    {
        var dx = a.x - b.x;
        var dz = a.z - b.z;
        return Mathf.Sqrt(dx * dx + dz * dz);
    }
}
