namespace ContinentOfCY.Shared.Chat
{
    public sealed class ChatWhisperLine
    {
        public ChatWhisperLine(string name, string text)
        {
            Name = name;
            Text = text;
        }

        public string Name { get; }
        public string Text { get; }
    }
}
