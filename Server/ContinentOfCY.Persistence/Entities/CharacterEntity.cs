namespace ContinentOfCY.Persistence.Entities;

public sealed class CharacterEntity
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public int GameServerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public byte Gender { get; set; }
    public byte Skin { get; set; }
    public byte EyeColor { get; set; }
    public byte HairColor { get; set; }
    public int Level { get; set; } = 1;
    public float X { get; set; }
    public float Z { get; set; }
}
