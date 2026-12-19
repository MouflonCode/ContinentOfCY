namespace ContinentOfCY.Game;

public static class CombatResolver
{
    public const float AttackRange = 2.5f;
    public const int BasicDamage = 12;

    public static bool TryHit(WorldEntity attacker, WorldEntity target, out int damage)
    {
        damage = 0;
        if (!target.Present || target.Hp <= 0)
        {
            return false;
        }

        var dx = attacker.X - target.X;
        var dz = attacker.Z - target.Z;
        if ((dx * dx) + (dz * dz) > AttackRange * AttackRange)
        {
            return false;
        }

        damage = BasicDamage;
        target.Hp = Math.Max(0, target.Hp - damage);
        return true;
    }
}
