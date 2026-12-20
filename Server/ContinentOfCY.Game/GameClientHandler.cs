using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class GameClientHandler
{
    private readonly GameWorld _world;
    private readonly WorldGate _gate;
    private readonly JoinService _join;
    private readonly PlayerCombatService _combat;
    private readonly SessionExit _exit;

    public GameClientHandler(GameWorld world, WorldGate gate, JoinService join, PlayerCombatService combat)
    {
        _world = world;
        _gate = gate;
        _join = join;
        _combat = combat;
        _exit = new SessionExit(world, gate, join);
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
            await _exit.LeaveAsync(session, cancellationToken);
        }
    }

    private async Task<GameSession?> JoinAsync(TcpGameConnection connection, CancellationToken cancellationToken)
    {
        var ticket = await ReadJoinAsync(connection, cancellationToken);
        if (ticket == null)
        {
            return null;
        }

        return await EnterWorldAsync(connection, ticket, cancellationToken);
    }

    private async Task<JoinTicket?> ReadJoinAsync(TcpGameConnection connection, CancellationToken cancellationToken)
    {
        var frame = await connection.ReceiveAsync(cancellationToken);
        if (frame == null || frame.Value.Opcode != Opcode.JoinWorldRequest)
        {
            return null;
        }

        var request = JoinWorldRequest.FromPayload(frame.Value.Payload);
        var ticket = await _join.ConsumeTicketAsync(request.EnterToken, cancellationToken);
        if (ticket == null)
        {
            await _gate.JoinReply.RejectAsync(connection, cancellationToken);
        }

        return ticket;
    }

    private async Task<GameSession> EnterWorldAsync(
        TcpGameConnection connection,
        JoinTicket ticket,
        CancellationToken cancellationToken)
    {
        await _exit.ReplacePreviousAsync(ticket, cancellationToken);
        var entity = _world.AddPlayer(ticket.Character);
        var session = new GameSession(connection, entity, ticket.AccountId);
        _world.Attach(session);
        var ok = _gate.JoinReply.Ok(ticket.Character, entity);
        SessionSend.Enqueue(session, Opcode.JoinWorldResponse, ok.ToPayload());
        _gate.Aoi.EnqueueVisibleWorld(session);
        await SessionSend.FlushAsync(session, cancellationToken);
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
                HaltMove(session);
                break;
            case Opcode.AttackIntent:
                Attack(session, AttackIntent.FromPayload(frame.Payload));
                break;
            case Opcode.WeaponStanceIntent:
                SetStance(session, WeaponStanceIntent.FromPayload(frame.Payload));
                break;
            case Opcode.ChatSend:
                await ChatAsync(session, ChatSend.FromPayload(frame.Payload), cancellationToken);
                break;
        }
    }

    private void ApplyMove(GameSession session, MoveIntent move)
    {
        if (!LivingBody.CanAct(session.Entity))
        {
            return;
        }

        _combat.Cancel(session.Entity);
        _world.Moves.Aim(session.Entity, move);
    }

    private void HaltMove(GameSession session)
    {
        _combat.Cancel(session.Entity);
        _world.Moves.Halt(session.Entity);
    }

    private void Attack(GameSession session, AttackIntent intent)
    {
        if (!LivingBody.CanAct(session.Entity))
        {
            return;
        }

        _combat.TryLock(session.Entity, intent);
    }

    private void SetStance(GameSession session, WeaponStanceIntent intent)
    {
        _combat.SetStance(session.Entity, intent.Stance);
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
}
