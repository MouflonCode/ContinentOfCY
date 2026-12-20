using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public sealed class HitDeaths
{
    private readonly GameWorld _world;
    private readonly PresenceService _presence;

    public HitDeaths(GameWorld world, PresenceService presence)
    {
        _world = world;
        _presence = presence;
    }

    public void Note(IReadOnlyList<CombatEvent> hits, long nowMs)
    {
        foreach (var hit in hits)
        {
            NoteOne(hit, nowMs);
        }
    }

    private void NoteOne(CombatEvent hit, long nowMs)
    {
        var target = _world.Find(hit.TargetId);
        if (target != null)
        {
            _presence.NoteDeath(target, nowMs);
        }
    }
}
