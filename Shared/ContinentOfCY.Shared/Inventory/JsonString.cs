using System.Text;

namespace ContinentOfCY.Shared.Inventory
{
    internal static class JsonString
    {
        public static string Read(JsonText text)
        {
            text.Expect('"');
            var builder = new StringBuilder();
            while (true)
            {
                var value = text.Take();
                if (value == '"')
                {
                    return builder.ToString();
                }

                builder.Append(Next(text, value));
            }
        }

        private static char Next(JsonText text, char value)
        {
            if (value != '\\')
            {
                return value;
            }

            return Escape(text.Take());
        }

        private static char Escape(char value)
        {
            if (Plain(value))
            {
                return value;
            }

            if (value == 'n')
            {
                return '\n';
            }

            if (value == 't')
            {
                return '\t';
            }

            throw JsonText.Fail("JSON string escape is invalid.");
        }

        private static bool Plain(char value)
        {
            return value == '"' || value == '\\' || value == '/';
        }
    }
}
