using Xunit;

namespace ContinentOfCY.Game.Tests;

public sealed class EnemyFactoryTests
{
    [Fact]
    public void CreateCopiesCombatStats()
    {
        var spawn = new SpawnPoint
        {
            Id = "camp",
            X = 0f,
            Z = 0f,
            Count = 1,
            Enemy = new EnemyAttributes
            {
                Name = "Dummy",
                Level = 1,
                MaxHp = 80,
                MaxMp = 20,
                BaseAttack = 8,
                DamageRate = 1f,
                Defense = 2,
                DefenseRate = 5,
                MagicDefense = 4,
                ItemRate = 0.3f,
                MoneyRate = 0.5f,
                AggroRadius = 6f,
                LeashRadius = 12f,
                HomeRadius = 16f,
                MoveSpeed = 3.5f
            }
        };

        var enemy = EnemyFactory.Create(SpawnLimits.FirstMonsterId, spawn, 0);
        Assert.Equal(20, enemy.MaxMp);
        Assert.Equal(20, enemy.Mp);
        Assert.Equal(2, enemy.Defense);
        Assert.Equal(5, enemy.DefenseRate);
        Assert.Equal(4, enemy.MagicDefense);
        Assert.Equal(0.3f, enemy.ItemRate);
        Assert.Equal(0.5f, enemy.MoneyRate);
    }
}
