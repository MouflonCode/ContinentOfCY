using System;

namespace ContinentOfCY.Shared.Chat
{
    public static class ChatCommand
    {
        public static bool Matches(string text, string command)
        {
            if (!Starts(text, command))
            {
                return false;
            }

            return EndsAtBoundary(text, command);
        }

        public static string Body(string text)
        {
            var space = text.IndexOf(' ');
            return space < 0 ? string.Empty : text.Substring(space + 1);
        }

        private static bool Starts(string text, string command)
        {
            return text.StartsWith(command, StringComparison.OrdinalIgnoreCase);
        }

        private static bool EndsAtBoundary(string text, string command)
        {
            return text.Length == command.Length || text[command.Length] == ' ';
        }
    }
}
