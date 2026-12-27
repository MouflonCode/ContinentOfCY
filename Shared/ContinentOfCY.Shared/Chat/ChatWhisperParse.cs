namespace ContinentOfCY.Shared.Chat
{
    public static class ChatWhisperParse
    {
        public static ChatDraft Read(string body)
        {
            var split = Split(body);
            if (split == null)
            {
                return ChatDraft.Fail("Whisper needs a character name and a message.");
            }

            return ChatDraft.Ready(ChatChannel.Whisper, split.Name, split.Text);
        }

        private static ChatWhisperLine? Split(string body)
        {
            var text = (body ?? string.Empty).Trim();
            var space = text.IndexOf(' ');
            if (space <= 0)
            {
                return null;
            }

            return Named(text.Substring(0, space), text.Substring(space + 1).Trim());
        }

        private static ChatWhisperLine? Named(string name, string text)
        {
            if (!ValidName(name) || text.Length == 0)
            {
                return null;
            }

            return new ChatWhisperLine(name, text);
        }

        private static bool ValidName(string name)
        {
            return name.Length >= ChatLimits.MinName && name.Length <= ChatLimits.MaxName;
        }
    }
}
