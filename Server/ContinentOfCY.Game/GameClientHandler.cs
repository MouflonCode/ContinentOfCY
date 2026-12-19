using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class GameClientHandler
{
    private readonly GameWorld _world;
    private readonly WorldGate _gate;
    private readonly JoinService _join;
    private readonly AttackService _attacks;

    public GameClientHandler(GameWorld world, WorldGate gate, JoinService join, AttackService attacks)
    {
        _world = world;
        _gate = gate;
        _join = join;
        _attacks = attacks;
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
        var character = await ReadJoinAsync(connection, cancellationToken);
        if (character == null)
        {
            return null;
        }

        return await EnterWorldAsync(connection, character, cancellationToken);
    }

    private async Task<CharacterInfo?> ReadJoinAsync(TcpGameConnection connection, CancellationToken cancellationToken)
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
            await _gate.JoinReply.RejectAsync(connection, cancellationToken);
        }

        return character;
    }

    private async Task<GameSession> EnterWorldAsync(
        TcpGameConnection connection,
        CharacterInfo character,
        CancellationToken cancellationToken)
    {
        var entity = _world.AddPlayer(character);
        var session = new GameSession(connection, entity);
        _world.Attach(session);
        var ok = _gate.JoinReply.Ok(character, entity);
        await connection.SendAsync(Opcode.JoinWorldResponse, ok.ToPayload(), cancellationToken);
        await _gate.Aoi.SendVisibleWorldAsync(session, cancellationToken);
        await _gate.Aoi.NotifyJoinAsync(session, cancellationToken);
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
                ApplyMove(session, MoveIntent.FromPayload(frame.Payload));
                break;
            case Opcode.StopMove:
                _world.Moves.Halt(session.Entity);
                break;
            case Opcode.AttackIntent:
                await AttackAsync(session, AttackIntent.FromPayload(frame.Payload), cancellationToken);
                break;
            case Opcode.ChatSend:
                await ChatAsync(session, ChatSend.FromPayload(frame.Payload), cancellationToken);
                break;
        }
    }

    private void ApplyMove(GameSession session, MoveIntent move)
    {
        _world.Moves.Aim(session.Entity, move);
    }

    private async Task AttackAsync(GameSession session, AttackIntent intent, CancellationToken cancellationToken)
    {
        var combat = _attacks.TryAttack(session.Entity, intent, Environment.TickCount64);
        if (combat == null)
        {
            return;
        }

        var target = _world.Find(combat.TargetId) ?? session.Entity;
        var packet = new OutboundPacket(Opcode.CombatEvent, combat.ToPayload());
        await _gate.Broadcaster.SendObserversAsync(session.Entity, target, packet, cancellationToken);
    }

    private async Task ChatAsync(GameSession session, ChatSend chat, CancellationToken cancellationToken)
    {
        var text = chat.Text.Trim();
        if (text.Length == 0 || text.Length > 120)
        {
            return;
        }

        var broadcast = new ChatBroadcast { Sender = session.Entity.Name, Text = text };
        var packet = new OutboundPacket(Opcode.ChatBroadcast, broadcast.ToPayload());
        await _gate.Broadcaster.SendAllAsync(packet, cancellationToken);
    }

    private async Task LeaveAsync(GameSession session, CancellationToken cancellationToken)
    {
        await _gate.Aoi.NotifyLeaveAsync(session, cancellationToken);
        _world.RemovePlayer(session.Entity.Id);
        await _join.SavePositionAsync(session.Entity.CharacterId, session.Entity.X, session.Entity.Z, cancellationToken);
    }
}
