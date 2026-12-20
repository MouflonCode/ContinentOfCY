namespace ContinentOfCY.Shared.Appearance
{
    public static class AppearanceHairStyles
    {
        public const byte Buns = 3;
        public const byte Beard = 4;
        private const byte Female = 1;

        public static bool Allowed(byte gender, byte style)
        {
            style = AppearanceLimits.ClampHairStyle(style);
            gender = AppearanceLimits.ClampGender(gender);
            if (style == Buns)
            {
                return gender == Female;
            }

            if (style == Beard)
            {
                return gender != Female;
            }

            return true;
        }

        public static byte Clamp(byte gender, byte style)
        {
            style = AppearanceLimits.ClampHairStyle(style);
            return Allowed(gender, style) ? style : (byte)0;
        }

        public static byte Next(byte gender, byte style)
        {
            var next = Step(style);
            for (var i = 0; i <= AppearanceLimits.MaxHairStyle; i++)
            {
                if (Allowed(gender, next))
                {
                    return next;
                }

                next = Step(next);
            }

            return 0;
        }

        private static byte Step(byte style)
        {
            return style >= AppearanceLimits.MaxHairStyle ? (byte)0 : (byte)(style + 1);
        }
    }
}
