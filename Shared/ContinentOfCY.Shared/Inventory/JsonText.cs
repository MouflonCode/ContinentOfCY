namespace ContinentOfCY.Shared.Inventory
{
    internal sealed class JsonText
    {
        private readonly string _text;
        private int _index;

        public JsonText(string text)
        {
            _text = text ?? string.Empty;
        }

        public bool Done => _index >= _text.Length;

        public char Peek()
        {
            return Done ? '\0' : _text[_index];
        }

        public char Take()
        {
            if (Done)
            {
                throw Fail("JSON ended early.");
            }

            return _text[_index++];
        }

        public void SkipSpace()
        {
            while (!Done && IsSpace(Peek()))
            {
                _index++;
            }
        }

        public void Expect(char want)
        {
            SkipSpace();
            if (Take() != want)
            {
                throw Fail("JSON expected '" + want + "'.");
            }
        }

        public static ItemCatalogException Fail(string message)
        {
            return new ItemCatalogException(message);
        }

        private static bool IsSpace(char value)
        {
            return value == ' ' || value == '\t' || value == '\r' || value == '\n';
        }
    }
}
