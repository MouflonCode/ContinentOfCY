using System.Collections.Generic;
using UnityEngine;

public sealed class EntityMotion : MonoBehaviour
{
    private const float Speed = 6f;
    private const float Height = 1f;
    private const float ArriveDistance = 0.05f;
    private const float IdleIgnoreDistance = 0.45f;
    private const float SnapDistance = 2.5f;
    private const float TurnSpeed = 14f;
    private const float MinBlendSeconds = 0.04f;
    private const float MaxBlendSeconds = 0.12f;
    private const float DefaultBlendSeconds = 0.05f;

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
    private float _serverYaw;
    private Vector3 _lookTarget;

    public void Snap(Vector3 position)
    {
        Snap(position, 0f);
    }

    public void Snap(Vector3 position, float yaw)
    {
        var grounded = Ground(position);
        transform.position = grounded;
        EntityFacing.Snap(transform, yaw);
        _serverYaw = yaw;
        _blendFrom = grounded;
        _blendTo = grounded;
        _serverPosition = grounded;
        _blendElapsed = _blendDuration;
        ClearPath();
        ClearLook();
        _guardLocal = false;
    }

    public void ApplyRemote(Vector3 position, float yaw)
    {
        _useServerYaw = true;
        _serverYaw = yaw;
        BeginBlend(Ground(position));
    }

    public void ApplyLocal(Vector3 position)
    {
        _serverPosition = Ground(position);
        if (_predicting || _guardLocal)
        {
            CorrectIfFar(_serverPosition);
            return;
        }

        CorrectIdle(_serverPosition);
    }

    public void PredictPath(List<Vector3> path)
    {
        _guardLocal = false;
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
        _guardLocal = true;
    }

    public void PredictStop()
    {
        ClearPath();
        _guardLocal = false;
    }

    public void EndLocalGuard()
    {
        _guardLocal = false;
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

    public void Tick(float deltaTime)
    {
        if (_predicting)
        {
            PredictStep(deltaTime);
        }
        else
        {
            BlendStep(deltaTime);
        }

        FaceCombatOrRemote(deltaTime);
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

    private void PredictStep(float deltaTime)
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

        MoveToward(_destination, deltaTime);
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

    private void BlendStep(float deltaTime)
    {
        if (_blendElapsed >= _blendDuration)
        {
            return;
        }

        _blendElapsed += deltaTime;
        var t = Mathf.Clamp01(_blendElapsed / _blendDuration);
        var next = Vector3.Lerp(_blendFrom, _blendTo, t);
        if (!_useServerYaw)
        {
            Face(next - transform.position, deltaTime);
        }

        transform.position = next;
    }

    private void MoveToward(Vector3 destination, float deltaTime)
    {
        var offset = destination - transform.position;
        offset.y = 0f;
        var distance = offset.magnitude;
        if (distance <= ArriveDistance)
        {
            return;
        }

        var step = Mathf.Min(distance, Speed * deltaTime);
        var next = transform.position + offset / distance * step;
        Face(offset, deltaTime);
        transform.position = next;
    }

    private void FaceCombatOrRemote(float deltaTime)
    {
        var blend = TurnBlend(deltaTime);
        if (_hasLookTarget)
        {
            EntityFacing.Look(transform, _lookTarget, blend);
            return;
        }

        if (_useServerYaw && !_predicting)
        {
            EntityFacing.Turn(transform, _serverYaw, blend);
        }
    }

    private void Face(Vector3 direction, float deltaTime)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f)
        {
            return;
        }

        var look = Quaternion.LookRotation(direction.normalized, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, TurnBlend(deltaTime));
    }

    private static float TurnBlend(float deltaTime)
    {
        return 1f - Mathf.Exp(-TurnSpeed * deltaTime);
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
