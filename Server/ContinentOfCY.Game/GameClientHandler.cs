using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class GameClientHandler
{
    private readonly GameWorld _world;
    private readonly GameBroadcaster _broadcaster;
    private readonly JoinService _join;

    public GameClientHandler(GameWorld world, GameBroadcaster broadcaster, JoinService join)
    {
        _world = world;
        _broadcaster = broadcaster;
        _join = join;
    }

    public async Task RunAsync(TcpGameConnection connection, CancellationToken cancellationToken)
    {
        var session = await JoinAsync(connection, cancellationToken);
        if (session == null)
        {
            return;
        }

        try
        {
            await ReadLoopAsync(session, cancellationToken);
        }
        finally
        {
            await LeaveAsync(session, cancellationToken);
        }
    }

    private async Task<GameSession?> JoinAsync(TcpGameConnection connection, CancellationToken cancellationToken)
    {
        var frame = await connection.ReceiveAsync(cancellationToken);
        if (frame == null || frame.Value.Opcode != Opcode.JoinWorldRequest)
        {
            return null;
        }

        var request = JoinWorldRequest.FromPayload(frame.Value.Payload);
        var character = await _join.ConsumeTicketAsync(request.EnterToken, cancellationToken);
        if (character == null)
        {
            var fail = new JoinWorldResponse { Success = false, Message = "Invalid enter token." };
            await connection.SendAsync(Opcode.JoinWorldResponse, fail.ToPayload(), cancellationToken);
            return null;
        }

        var entity = _world.AddPlayer(character);
        var session = new GameSession(connection, entity);
        _world.Attach(session);
        var ok = new JoinWorldResponse { Success = true, Message = "OK", Character = character };
        await connection.SendAsync(Opcode.JoinWorldResponse, ok.ToPayload(), cancellationToken);
        await SendVisibleWorldAsync(session, cancellationToken);
        await _broadcaster.SendNearbyAsync(entity, Opcode.EntitySpawn, WorldPackets.ToSpawn(entity).ToPayload(), cancellationToken);
        return session;
    }

    private async Task ReadLoopAsync(GameSession session, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            var frame = await session.Connection.ReceiveAsync(cancellationToken);
            if (frame == null)
            {
                return;
            }

            await HandleAsync(session, frame.Value, cancellationToken);
        }
    }

    private async Task HandleAsync(GameSession session, PacketFrame frame, CancellationToken cancellationToken)
    {
        switch (frame.Opcode)
        {
            case Opcode.MoveIntent:
                var move = MoveIntent.FromPayload(frame.Payload);
                _world.SetDestination(session.Entity.Id, move.X, move.Z);
                break;
            case Opcode.AttackIntent:
                await AttackAsync(session, AttackIntent.FromPayload(frame.Payload), cancellationToken);
                break;
            case Opcode.ChatSend:
                await ChatAsync(session, ChatSend.FromPayload(frame.Payload), cancellationToken);
                break;
        }
    }

    private async Task AttackAsync(GameSession session, AttackIntent intent, CancellationToken cancellationToken)
    {
        var target = _world.Find(intent.TargetId);
        if (target == null || !CombatResolver.TryHit(session.Entity, target, out var damage))
        {
            return;
        }

        var combat = new CombatEvent
        {
            AttackerId = session.Entity.Id,
            TargetId = target.Id,
            Damage = damage,
            TargetHp = target.Hp
        };
        await _broadcaster.SendNearbyAsync(session.Entity, Opcode.CombatEvent, combat.ToPayload(), cancellationToken);
        if (target.Hp == 0 && target.Kind == EntityKind.Monster)
        {
            target.Hp = target.MaxHp;
            await _broadcaster.SendNearbyAsync(target, Opcode.EntitySpawn, WorldPackets.ToSpawn(target).ToPayload(), cancellationToken);
        }
    }

    private async Task ChatAsync(GameSession session, ChatSend chat, CancellationToken cancellationToken)
    {
        var text = chat.Text.Trim();
        if (text.Length == 0 || text.Length > 120)
        {
            return;
        }

        var broadcast = new ChatBroadcast { Sender = session.Entity.Name, Text = text };
        await _broadcaster.SendAllAsync(Opcode.ChatBroadcast, broadcast.ToPayload(), cancellationToken);
    }

    private async Task SendVisibleWorldAsync(GameSession session, CancellationToken cancellationToken)
    {
        foreach (var entity in _world.Snapshot())
        {
            if (entity.Id == session.Entity.Id || !Interest.IsNearby(session.Entity, entity))
            {
                continue;
            }

            await session.Connection.SendAsync(Opcode.EntitySpawn, WorldPackets.ToSpawn(entity).ToPayload(), cancellationToken);
        }
    }

    private async Task LeaveAsync(GameSession session, CancellationToken cancellationToken)
    {
        _world.RemovePlayer(session.Entity.Id);
        await _join.SavePositionAsync(session.Entity.CharacterId, session.Entity.X, session.Entity.Z, cancellationToken);
        var despawn = new EntityDespawn { EntityId = session.Entity.Id };
        await _broadcaster.SendAllAsync(Opcode.EntityDespawn, despawn.ToPayload(), cancellationToken);
    }
}
