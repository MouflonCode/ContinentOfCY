namespace ContinentOfCY.Shared.Combat
{
    public readonly struct FacingPose
    {
        public FacingPose(float yaw, CombatPoint point)
        {
            Yaw = yaw;
            Point = point;
        }

        public float Yaw { get; }
        public CombatPoint Point { get; }
    }
}
