using System;

namespace ContinentOfCY.Shared.Chat
{
    public static class ChatMark
    {
        public static bool TryParse(string text, out ChatDraft draft)
        {
            draft = ChatDraft.Drop();
            if (text[0] == '~')
            {
                draft = Later(ChatChannel.Party, text.Substring(1));
                return true;
            }

            if (text.StartsWith("@@", StringComparison.Ordinal))
            {
                draft = Later(ChatChannel.Alliance, text.Substring(2));
                return true;
            }

            if (text[0] == '@')
            {
                draft = Later(ChatChannel.Guild, text.Substring(1));
                return true;
            }

            return false;
        }

        private static ChatDraft Later(ChatChannel channel, string body)
        {
            var text = (body ?? string.Empty).Trim();
            if (text.Length == 0)
            {
                return ChatDraft.Fail("Message is empty.");
            }

            return ChatDraft.Ready(channel, string.Empty, text);
        }
    }
}
