using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class AoiService
{
    private readonly GameWorld _world;
    private readonly List<GameSession> _sessions = new();
    private readonly List<int> _nearby = new();
    private readonly List<int> _known = new();

    public AoiService(GameWorld world)
    {
        _world = world;
    }

    public async Task SyncAsync(CancellationToken cancellationToken)
    {
        _world.CopySessions(_sessions);
        foreach (var session in _sessions)
        {
            await SyncSessionAsync(session, cancellationToken);
        }
    }

    public Task SendVisibleWorldAsync(GameSession session, CancellationToken cancellationToken)
    {
        return SyncSessionAsync(session, cancellationToken);
    }

    public async Task NotifyJoinAsync(GameSession joined, CancellationToken cancellationToken)
    {
        _world.CopySessions(_sessions);
        foreach (var session in _sessions)
        {
            await OfferAsync(session, joined.Entity, cancellationToken);
        }
    }

    public async Task NotifyLeaveAsync(GameSession left, CancellationToken cancellationToken)
    {
        _world.CopySessions(_sessions);
        foreach (var session in _sessions)
        {
            await DropAsync(session, left.Entity.Id, cancellationToken);
        }
    }

    private async Task SyncSessionAsync(GameSession session, CancellationToken cancellationToken)
    {
        await EnterNearbyAsync(session, cancellationToken);
        await LeaveFarAsync(session, cancellationToken);
    }

    private async Task EnterNearbyAsync(GameSession session, CancellationToken cancellationToken)
    {
        _world.QueryNearby(session.Entity, Interest.LeaveRadius, _nearby);
        foreach (var id in _nearby)
        {
            var entity = _world.Find(id);
            if (entity != null)
            {
                await OfferAsync(session, entity, cancellationToken);
            }
        }
    }

    private async Task LeaveFarAsync(GameSession session, CancellationToken cancellationToken)
    {
        CopyKnown(session, _known);
        foreach (var id in _known)
        {
            if (!AoiView.ShouldKeep(session, _world.Find(id)))
            {
                await DropAsync(session, id, cancellationToken);
            }
        }
    }

    private async Task OfferAsync(GameSession session, WorldEntity entity, CancellationToken cancellationToken)
    {
        if (!AoiView.ShouldSpawn(session, entity))
        {
            return;
        }

        Remember(session, entity.Id);
        await session.Connection.SendAsync(Opcode.EntitySpawn, WorldPackets.ToSpawn(entity).ToPayload(), cancellationToken);
    }

    private async Task DropAsync(GameSession session, int entityId, CancellationToken cancellationToken)
    {
        if (session.Entity.Id == entityId || !Forget(session, entityId))
        {
            return;
        }

        var despawn = new EntityDespawn { EntityId = entityId };
        await session.Connection.SendAsync(Opcode.EntityDespawn, despawn.ToPayload(), cancellationToken);
    }

    private static void Remember(GameSession session, int entityId)
    {
        lock (session.Known)
        {
            session.Known.Add(entityId);
        }
    }

    private static bool Forget(GameSession session, int entityId)
    {
        lock (session.Known)
        {
            return session.Known.Remove(entityId);
        }
    }

    private static void CopyKnown(GameSession session, List<int> into)
    {
        into.Clear();
        lock (session.Known)
        {
            into.AddRange(session.Known);
        }
    }
}
