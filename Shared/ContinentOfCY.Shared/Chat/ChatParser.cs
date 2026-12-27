namespace ContinentOfCY.Shared.Chat
{
    public static class ChatParser
    {
        public static ChatDraft Parse(string raw)
        {
            var text = (raw ?? string.Empty).Trim();
            if (text.Length == 0)
            {
                return ChatDraft.Drop();
            }

            if (text.Length > ChatLimits.MaxText)
            {
                return ChatDraft.Fail("Message is too long.");
            }

            return Route(text);
        }

        private static ChatDraft Route(string text)
        {
            if (ChatMark.TryParse(text, out var marked))
            {
                return marked;
            }

            if (text[0] == '/')
            {
                return ChatSlash.Parse(text);
            }

            return ChatDraft.Ready(ChatChannel.Say, string.Empty, text);
        }
    }
}
