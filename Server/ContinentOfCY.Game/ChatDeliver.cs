using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public static class ChatDeliver
{
    public static async Task SendAsync(
        List<GameSession> sessions,
        ChatBroadcast broadcast,
        CancellationToken cancellationToken)
    {
        var payload = broadcast.ToPayload();
        foreach (var session in sessions)
        {
            SessionSend.Enqueue(session, Opcode.ChatBroadcast, payload);
        }

        await SessionSend.FlushAllAsync(sessions, new List<Task>(), cancellationToken);
    }

    public static Task ReplyAsync(GameSession session, ChatBroadcast broadcast, CancellationToken cancellationToken)
    {
        return SendAsync(new List<GameSession> { session }, broadcast, cancellationToken);
    }
}
