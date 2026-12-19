using UnityEngine;

public static class MountSocket
{
    public const string SocketName = "MountSocket";
    public const string RiderName = "CharacterVisual";

    public static Transform Ensure(Transform entityRoot)
    {
        var existing = entityRoot.Find(SocketName);
        if (existing != null)
        {
            return existing;
        }

        var socket = new GameObject(SocketName).transform;
        socket.SetParent(entityRoot, false);
        socket.localPosition = Vector3.zero;
        return socket;
    }

    public static Transform Rider(Transform entityRoot)
    {
        return entityRoot.Find(RiderName);
    }
}
