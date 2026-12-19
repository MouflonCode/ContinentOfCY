namespace ContinentOfCY.Game;

public sealed class WorldMovers
{
    private readonly RoamService _roam;
    private readonly PlayerMoveService _players;

    public WorldMovers(RoamService roam, PlayerMoveService players)
    {
        _roam = roam;
        _players = players;
    }

    public void Tick(long nowMs)
    {
        _roam.Tick(nowMs);
        _players.Tick();
    }
}
