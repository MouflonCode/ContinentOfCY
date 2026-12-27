using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Progress;

namespace ContinentOfCY.Game;

public static class CharacterProgress
{
    public static ExperienceEvent Add(WorldEntity player, int amount)
    {
        player.Level = LevelCurve.Clamp(player.Level);
        var gained = amount < 0 ? 0 : amount;
        var leveled = Apply(player, gained);
        if (leveled)
        {
            player.Hp = player.MaxHp;
        }

        return Event(player, gained, leveled);
    }

    private static bool Apply(WorldEntity player, int amount)
    {
        if (LevelCurve.IsMax(player.Level) || amount < 1)
        {
            player.Experience = LevelCurve.IsMax(player.Level) ? 0 : player.Experience;
            return false;
        }

        player.Experience += amount;
        return Advance(player);
    }

    private static bool Advance(WorldEntity player)
    {
        var leveled = false;
        while (CanAdvance(player))
        {
            player.Experience -= LevelCurve.NeedToAdvance(player.Level);
            player.Level++;
            leveled = true;
        }

        if (LevelCurve.IsMax(player.Level))
        {
            player.Experience = 0;
        }

        return leveled;
    }

    private static bool CanAdvance(WorldEntity player)
    {
        return !LevelCurve.IsMax(player.Level)
            && player.Experience >= LevelCurve.NeedToAdvance(player.Level);
    }

    private static ExperienceEvent Event(WorldEntity player, int amount, bool leveled)
    {
        return new ExperienceEvent
        {
            PlayerId = player.Id,
            Amount = amount,
            Experience = player.Experience,
            ExperienceToNext = LevelCurve.NeedToAdvance(player.Level),
            Level = player.Level,
            Leveled = leveled,
            Hp = player.Hp,
            MaxHp = player.MaxHp
        };
    }
}
