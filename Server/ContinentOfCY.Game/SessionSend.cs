using System.Net.Sockets;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public static class SessionSend
{
    private const int TimeoutMs = 1000;

    public static void Enqueue(GameSession session, Opcode opcode, byte[] payload)
    {
        session.Outbox.Append(opcode, payload);
    }

    public static void Enqueue(GameSession session, Opcode opcode, PacketWriter writer)
    {
        session.Outbox.Append(opcode, writer);
    }

    public static async Task FlushAsync(GameSession session, CancellationToken cancellationToken)
    {
        using var timeout = Timeout(cancellationToken);
        await FlushCoreAsync(session, timeout.Token);
    }

    public static async Task FlushAllAsync(
        List<GameSession> sessions,
        List<Task> into,
        CancellationToken cancellationToken)
    {
        using var timeout = Timeout(cancellationToken);
        into.Clear();
        foreach (var session in sessions)
        {
            QueueFlush(session, into, timeout.Token);
        }

        await Task.WhenAll(into);
    }

    private static void QueueFlush(GameSession session, List<Task> into, CancellationToken cancellationToken)
    {
        if (session.Outbox.HasPending)
        {
            into.Add(FlushCoreAsync(session, cancellationToken));
        }
    }

    private static async Task FlushCoreAsync(GameSession session, CancellationToken cancellationToken)
    {
        try
        {
            await session.Outbox.FlushAsync(session.Connection, cancellationToken);
        }
        catch (Exception ex) when (Gone(ex))
        {
            session.Connection.Close();
        }
    }

    private static CancellationTokenSource Timeout(CancellationToken cancellationToken)
    {
        var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeoutMs);
        return timeout;
    }

    private static bool Gone(Exception ex)
    {
        return ex is IOException or ObjectDisposedException or SocketException or OperationCanceledException;
    }
}
