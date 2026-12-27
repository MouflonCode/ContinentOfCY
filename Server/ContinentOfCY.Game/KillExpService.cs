using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Progress;

namespace ContinentOfCY.Game;

public sealed class KillExpService
{
    private readonly IExpParties _parties;
    private readonly GameWorld _world;
    private readonly ExpSettings _exp;
    private readonly ExpRecipients _recipients = new();
    private readonly List<WorldEntity> _players = new();
    private readonly List<ExperienceEvent> _gains = new();

    public KillExpService(GameWorld world, IExpParties parties)
        : this(world, parties, ExpRate.Default)
    {
    }

    public KillExpService(GameWorld world, IExpParties parties, int rate)
        : this(world, parties, new ExpSettings(rate))
    {
    }

    public KillExpService(GameWorld world, IExpParties parties, ExpSettings exp)
    {
        _world = world;
        _parties = parties;
        _exp = exp;
    }

    public IReadOnlyList<ExperienceEvent> Gains => _gains;

    public void BeginTick()
    {
        _gains.Clear();
    }

    public void Award(WorldEntity monster)
    {
        _recipients.Collect(_world, monster, _parties, _players);
        if (_players.Count == 0)
        {
            return;
        }

        Split(monster);
    }

    private void Split(WorldEntity monster)
    {
        var totalLevel = TotalLevel();
        var pot = PartyExpShare.Total(KillValue(monster, totalLevel), _players.Count);
        foreach (var player in _players)
        {
            Give(player, PartyExpShare.ForMember(pot, player.Level, totalLevel));
        }
    }

    private int KillValue(WorldEntity monster, int totalLevel)
    {
        var average = totalLevel / _players.Count;
        return MonsterExp.ForCharacter(monster.Level, average);
    }

    private int TotalLevel()
    {
        var total = 0;
        foreach (var player in _players)
        {
            total += LevelCurve.Clamp(player.Level);
        }

        return total;
    }

    private void Give(WorldEntity player, int amount)
    {
        if (amount < 1)
        {
            return;
        }

        _gains.Add(CharacterProgress.Add(player, ExpRate.Apply(amount, _exp.Rate)));
    }
}
