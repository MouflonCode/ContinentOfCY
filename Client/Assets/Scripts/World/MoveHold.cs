using UnityEngine;

public sealed class MoveHold
{
    private const float ResendSeconds = 0.08f;
    private const float MinDelta = 0.35f;

    private bool _holding;
    private Vector3 _lastPoint;
    private float _nextSendTime;

    public bool TrySample(bool held, Vector3 point, out bool sendMove, out bool sendStop)
    {
        sendMove = false;
        sendStop = false;
        if (!held)
        {
            return Released(out sendStop);
        }

        sendMove = ShouldSend(point);
        _holding = true;
        if (sendMove)
        {
            Remember(point);
        }

        return sendMove;
    }

    private bool Released(out bool sendStop)
    {
        sendStop = _holding;
        _holding = false;
        return sendStop;
    }

    private bool ShouldSend(Vector3 point)
    {
        if (!_holding)
        {
            return true;
        }

        if (Time.unscaledTime >= _nextSendTime)
        {
            return true;
        }

        return HorizontalDistance(point, _lastPoint) >= MinDelta;
    }

    private void Remember(Vector3 point)
    {
        _lastPoint = point;
        _nextSendTime = Time.unscaledTime + ResendSeconds;
    }

    private static float HorizontalDistance(Vector3 a, Vector3 b)
    {
        var dx = a.x - b.x;
        var dz = a.z - b.z;
        return Mathf.Sqrt(dx * dx + dz * dz);
    }
}
