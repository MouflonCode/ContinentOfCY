using UnityEngine;

public sealed class EntityPickVolume : MonoBehaviour
{
    private const float Width = 1.45f;
    private const float Height = 2.5f;
    private const float CenterY = 0.7f;

    private Collider _collider;

    public int EntityId { get; private set; }
    public bool Targetable { get; private set; } = true;

    public void Bind(int entityId)
    {
        EntityId = entityId;
        EnsureVolume();
        SetTargetable(true);
    }

    public void SetTargetable(bool targetable)
    {
        Targetable = targetable;
        EnsureVolume();
        _collider.enabled = targetable;
    }

    private void EnsureVolume()
    {
        if (_collider != null)
        {
            return;
        }

        _collider = CreateVolume();
    }

    private Collider CreateVolume()
    {
        var volume = new GameObject("PickVolume");
        volume.transform.SetParent(transform, false);
        volume.transform.localPosition = new Vector3(0f, CenterY, 0f);
        var box = volume.AddComponent<BoxCollider>();
        box.size = new Vector3(Width, Height, Width);
        return box;
    }
}
