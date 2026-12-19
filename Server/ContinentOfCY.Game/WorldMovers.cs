using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public sealed class WorldMovers
{
    private readonly AggroService _aggro;
    private readonly RoamService _roam;
    private readonly PlayerMoveService _players;
    private readonly List<CombatEvent> _hits = new();

    public WorldMovers(AggroService aggro, RoamService roam, PlayerMoveService players)
    {
        _aggro = aggro;
        _roam = roam;
        _players = players;
    }

    public IReadOnlyList<CombatEvent> Hits => _hits;

    public void Tick(long nowMs)
    {
        _aggro.Tick(nowMs, _hits);
        _roam.Tick(nowMs);
        _players.Tick();
    }
}
