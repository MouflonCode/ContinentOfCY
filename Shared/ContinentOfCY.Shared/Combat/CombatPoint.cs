namespace ContinentOfCY.Shared.Combat
{
    public readonly struct CombatPoint
    {
        public CombatPoint(float x, float z)
        {
            X = x;
            Z = z;
        }

        public float X { get; }
        public float Z { get; }
    }
}
