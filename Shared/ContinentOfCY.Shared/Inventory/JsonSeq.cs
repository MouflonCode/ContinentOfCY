namespace ContinentOfCY.Shared.Inventory
{
    internal static class JsonSeq
    {
        public static bool Closed(JsonText text, char end)
        {
            text.SkipSpace();
            if (text.Peek() != end)
            {
                return false;
            }

            text.Take();
            return true;
        }

        public static bool Comma(JsonText text)
        {
            text.SkipSpace();
            if (text.Peek() != ',')
            {
                return false;
            }

            text.Take();
            return true;
        }
    }
}
