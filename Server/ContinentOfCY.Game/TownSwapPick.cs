namespace ContinentOfCY.Game;

public readonly struct TownSwapPick
{
    public TownSwapPick(int enterId, int leaveId)
    {
        EnterId = enterId;
        LeaveId = leaveId;
    }

    public int EnterId { get; }
    public int LeaveId { get; }
    public bool Found => EnterId != 0 && LeaveId != 0;
}
