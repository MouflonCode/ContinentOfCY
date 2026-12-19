namespace ContinentOfCY.Game;

internal sealed class EnemyAttributesDto
{
    public string? Name { get; set; }
    public int Level { get; set; }
    public int MaxHp { get; set; }
    public int BaseAttack { get; set; }
    public float DamageRate { get; set; }
}
