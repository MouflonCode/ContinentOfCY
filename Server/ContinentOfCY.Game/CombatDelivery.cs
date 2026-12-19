using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public sealed class CombatDelivery
{
    public CombatDelivery(ProjectileService projectiles, LineFire lines, WalkGrid grid)
    {
        Projectiles = projectiles;
        Lines = lines;
        Grid = grid;
    }

    public ProjectileService Projectiles { get; }
    public LineFire Lines { get; }
    public WalkGrid Grid { get; }
}
