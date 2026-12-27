using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Shared.Chat
{
    public static class ChatNote
    {
        public static ChatBroadcast Line(ChatChannel channel, string sender, string target, string text)
        {
            return new ChatBroadcast
            {
                Channel = channel,
                Sender = sender ?? string.Empty,
                Target = target ?? string.Empty,
                Text = text ?? string.Empty
            };
        }

        public static ChatBroadcast System(string text)
        {
            return Line(ChatChannel.System, string.Empty, string.Empty, text);
        }
    }
}
