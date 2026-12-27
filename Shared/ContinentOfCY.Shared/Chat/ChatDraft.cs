namespace ContinentOfCY.Shared.Chat
{
    public sealed class ChatDraft
    {
        public bool Ok { get; set; }
        public bool Silent { get; set; }
        public ChatChannel Channel { get; set; }
        public string Target { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string Error { get; set; } = string.Empty;

        public static ChatDraft Drop()
        {
            return new ChatDraft { Silent = true };
        }

        public static ChatDraft Fail(string error)
        {
            return new ChatDraft { Error = error ?? string.Empty };
        }

        public static ChatDraft Ready(ChatChannel channel, string target, string text)
        {
            return new ChatDraft
            {
                Ok = true,
                Channel = channel,
                Target = target ?? string.Empty,
                Text = text ?? string.Empty
            };
        }
    }
}
