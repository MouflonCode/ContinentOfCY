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
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeoutMs);
        try
        {
            await session.Outbox.FlushAsync(session.Connection, timeout.Token);
        }
        catch (Exception ex) when (Gone(ex))
        {
            session.Connection.Close();
        }
    }

    public static async Task FlushAllAsync(
        List<GameSession> sessions,
        List<Task> into,
        CancellationToken cancellationToken)
    {
        into.Clear();
        foreach (var session in sessions)
        {
            into.Add(FlushAsync(session, cancellationToken));
        }

        await Task.WhenAll(into);
    }

    private static bool Gone(Exception ex)
    {
        return ex is IOException or ObjectDisposedException or SocketException or OperationCanceledException;
    }
}
