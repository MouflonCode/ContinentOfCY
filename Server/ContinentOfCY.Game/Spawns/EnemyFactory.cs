using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public static class EnemyFactory
{
    public static WorldEntity Create(int id, SpawnPoint spawn, int index)
    {
        var position = SpawnPlacement.At(spawn, index);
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
            Hp = spawn.Enemy.MaxHp,
            MaxHp = spawn.Enemy.MaxHp,
            Level = spawn.Enemy.Level,
            BaseAttack = spawn.Enemy.BaseAttack,
            DamageRate = spawn.Enemy.DamageRate,
            Present = true
        };
    }
}
