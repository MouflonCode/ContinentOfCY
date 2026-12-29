namespace ContinentOfCY.Shared.Inventory
{
    internal static class JsonNumber
    {
        public static bool Starts(char start)
        {
            return start == '-' || IsDigit(start);
        }

        public static int Read(JsonText text)
        {
            var sign = ReadSign(text);
            var value = ReadDigits(text);
            return sign * value;
        }

        private static int ReadSign(JsonText text)
        {
            if (text.Peek() != '-')
            {
                return 1;
            }

            text.Take();
            return -1;
        }

        private static int ReadDigits(JsonText text)
        {
            if (!IsDigit(text.Peek()))
            {
                throw JsonText.Fail("JSON number is invalid.");
            }

            var value = 0;
            while (IsDigit(text.Peek()))
            {
                value = value * 10 + (text.Take() - '0');
            }

            return value;
        }

        private static bool IsDigit(char value)
        {
            return value >= '0' && value <= '9';
        }
    }
}
