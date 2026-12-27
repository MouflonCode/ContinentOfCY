namespace ContinentOfCY.Game;

public sealed class CharacterSave
{
    public int CharacterId { get; set; }
    public float X { get; set; }
    public float Z { get; set; }
    public int Level { get; set; }
    public long Experience { get; set; }

    public static CharacterSave From(WorldEntity entity, float x, float z)
    {
        return new CharacterSave
        {
            CharacterId = entity.CharacterId,
            X = x,
            Z = z,
            Level = entity.Level,
            Experience = entity.Experience
        };
    }
}
