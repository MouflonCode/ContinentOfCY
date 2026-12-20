namespace ContinentOfCY.Shared.Appearance
{
    public static class AppearanceLimits
    {
        public const byte MaxGender = 1;
        public const byte MaxSkin = 20;
        public const byte MaxEyeColor = 8;
        public const byte MaxHairColor = 4;
        public const byte MaxHairStyle = 4;

        public static byte ClampGender(byte value)
        {
            return Clamp(value, MaxGender);
        }

        public static byte ClampSkin(byte value)
        {
            return Clamp(value, MaxSkin);
        }

        public static byte ClampEyeColor(byte value)
        {
            return Clamp(value, MaxEyeColor);
        }

        public static byte ClampHairColor(byte value)
        {
            return Clamp(value, MaxHairColor);
        }

        public static byte ClampHairStyle(byte value)
        {
            return Clamp(value, MaxHairStyle);
        }

        public static byte Clamp(byte value, byte maxInclusive)
        {
            return value > maxInclusive ? maxInclusive : value;
        }
    }
}
