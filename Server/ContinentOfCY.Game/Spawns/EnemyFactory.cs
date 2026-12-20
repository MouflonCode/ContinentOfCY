using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Pathing;

namespace ContinentOfCY.Game;

public static class EnemyFactory
{
    public static WorldEntity Create(int id, SpawnPoint spawn, int index)
    {
        var position = OpenPosition(spawn, index);
        EnemyDefaults.Fill(spawn.Enemy);
        return new WorldEntity
        {
            Id = id,
            Kind = EntityKind.Monster,
            Name = spawn.Enemy.Name,
            X = position.X,
            Z = position.Z,
            DestX = position.X,
            DestZ = position.Z,
            SpawnX = position.X,
            SpawnZ = position.Z,
            RoamRadius = spawn.RoamRadius,
            AggroRadius = spawn.Enemy.AggroRadius,
            LeashRadius = spawn.Enemy.LeashRadius,
            HomeRadius = spawn.Enemy.HomeRadius,
            MoveSpeed = spawn.Enemy.MoveSpeed,
            Hp = spawn.Enemy.MaxHp,
            MaxHp = spawn.Enemy.MaxHp,
            Mp = spawn.Enemy.MaxMp,
            MaxMp = spawn.Enemy.MaxMp,
            Level = spawn.Enemy.Level,
            BaseAttack = spawn.Enemy.BaseAttack,
            DamageRate = spawn.Enemy.DamageRate,
            Defense = spawn.Enemy.Defense,
            DefenseRate = spawn.Enemy.DefenseRate,
            MagicDefense = spawn.Enemy.MagicDefense,
            ItemRate = spawn.Enemy.ItemRate,
            MoneyRate = spawn.Enemy.MoneyRate,
            Present = true
        };
    }

    private static Waypoint OpenPosition(SpawnPoint spawn, int index)
    {
        var placed = SpawnPlacement.At(spawn, index);
        var grid = new WalkGrid();
        if (GridOpen.TryNearest(grid, placed.X, placed.Z, out var open))
        {
            return open;
        }

        throw new SpawnConfigException($"Spawn '{spawn.Id}' has no nearby walkable cell.");
    }
}
