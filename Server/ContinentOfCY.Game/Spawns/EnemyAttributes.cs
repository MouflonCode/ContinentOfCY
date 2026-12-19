namespace ContinentOfCY.Game;

public sealed class EnemyAttributes
{
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }
    public int MaxHp { get; set; }
    public int BaseAttack { get; set; }
    public float DamageRate { get; set; }
    public float AggroRadius { get; set; }
    public float LeashRadius { get; set; }
    public float HomeRadius { get; set; }
    public float MoveSpeed { get; set; }
}
