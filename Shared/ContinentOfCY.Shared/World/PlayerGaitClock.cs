namespace ContinentOfCY.Shared.World
{
    public sealed class PlayerGaitClock
    {
        public float FieldMoveSeconds { get; private set; }

        public void Rest()
        {
            FieldMoveSeconds = 0f;
        }

        public float Advance(float x, float z, float deltaSeconds)
        {
            FieldMoveSeconds = PlayerGait.NextFieldSeconds(x, z, FieldMoveSeconds, deltaSeconds);
            return PlayerGait.Speed(x, z, FieldMoveSeconds);
        }

        public bool Running(float x, float z)
        {
            return PlayerGait.Running(x, z, FieldMoveSeconds);
        }
    }
}
