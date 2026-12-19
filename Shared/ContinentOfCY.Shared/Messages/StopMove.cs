namespace ContinentOfCY.Shared.Messages
{
    public sealed class StopMove
    {
        public byte[] ToPayload()
        {
            return new byte[0];
        }

        public static StopMove FromPayload(byte[] payload)
        {
            return new StopMove();
        }
    }
}
