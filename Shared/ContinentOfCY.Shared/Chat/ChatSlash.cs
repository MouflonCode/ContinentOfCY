namespace ContinentOfCY.Shared.Chat
{
    public static class ChatSlash
    {
        public static ChatDraft Parse(string text)
        {
            if (WhisperCommand(text))
            {
                return ChatWhisperParse.Read(ChatCommand.Body(text));
            }

            if (ChatCommand.Matches(text, "/post"))
            {
                return Post(ChatCommand.Body(text));
            }

            return ChatDraft.Fail("Unknown command.");
        }

        private static bool WhisperCommand(string text)
        {
            if (ChatCommand.Matches(text, "/w"))
            {
                return true;
            }

            if (ChatCommand.Matches(text, "/whisper"))
            {
                return true;
            }

            return ChatCommand.Matches(text, "/pm");
        }

        private static ChatDraft Post(string body)
        {
            var text = (body ?? string.Empty).Trim();
            if (text.Length == 0)
            {
                return ChatDraft.Fail("Post needs a message.");
            }

            return ChatDraft.Ready(ChatChannel.Post, string.Empty, text);
        }
    }
}
