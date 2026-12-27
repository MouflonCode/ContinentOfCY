namespace ContinentOfCY.Shared.Progress
{
    public static class MonsterExp
    {
        public const int SafeGap = 10;

        public static int ForCharacter(int monsterLevel, int characterLevel)
        {
            var exp = Base(monsterLevel);
            exp = Penalize(exp, monsterLevel, characterLevel);
            return exp < 1 ? 1 : exp;
        }

        public static int Base(int monsterLevel)
        {
            var level = monsterLevel < 1 ? 1 : monsterLevel;
            return ((level + 25) * level) / 3;
        }

        private static int Penalize(int exp, int monsterLevel, int characterLevel)
        {
            var player = LevelCurve.Clamp(characterLevel);
            var monster = monsterLevel < 1 ? 1 : monsterLevel;
            if (player <= monster + SafeGap)
            {
                return exp;
            }

            return (exp * (monster + SafeGap)) / player;
        }
    }
}
