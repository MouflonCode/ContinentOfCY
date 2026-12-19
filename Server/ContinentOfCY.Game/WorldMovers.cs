using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public sealed class WorldMovers
{
    private readonly AggroService _aggro;
    private readonly RoamService _roam;
    private readonly PlayerMoveService _players;
    private readonly PlayerCombatService _combat;
    private readonly ProjectileService _projectiles;
    private readonly List<CombatEvent> _hits = new();
    private readonly List<ProjectileEvent> _shots = new();

    public WorldMovers(
        AggroService aggro,
        RoamService roam,
        PlayerMoveService players,
        PlayerCombatService combat,
        ProjectileService projectiles)
    {
        _aggro = aggro;
        _roam = roam;
        _players = players;
        _combat = combat;
        _projectiles = projectiles;
    }

    public IReadOnlyList<CombatEvent> Hits => _hits;
    public IReadOnlyList<ProjectileEvent> Shots => _shots;

    public void Tick(long nowMs, float deltaSeconds)
    {
        _aggro.Tick(nowMs, _hits);
        _roam.Tick(nowMs);
        _players.Tick();
        _shots.Clear();
        _combat.Tick(nowMs, deltaSeconds, _hits, _shots);
    }

    public void TickProjectiles(long nowMs)
    {
        _projectiles.Tick(nowMs, _hits);
    }
}
