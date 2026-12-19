using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Game;

public sealed class AggroAcquire
{
    private readonly GameWorld _world;
    private readonly List<WorldEntity> _entities = new();
    private readonly List<int> _nearby = new();
    private readonly List<int> _offered = new();
    private readonly HashSet<int> _offeredSet = new();

    public AggroAcquire(GameWorld world)
    {
        _world = world;
    }

    public void Collect(List<int> started)
    {
        ResetOffers();
        OfferFromPlayers();
        CommitOffers(started);
    }

    private void ResetOffers()
    {
        _offered.Clear();
        _offeredSet.Clear();
    }

    private void OfferFromPlayers()
    {
        _world.CopyEntities(_entities);
        foreach (var entity in _entities)
        {
            OfferFromPlayer(entity);
        }
    }

    private void OfferFromPlayer(WorldEntity player)
    {
        if (!AggroRules.IsPlayerTarget(player))
        {
            return;
        }

        _world.QueryNearby(player, _world.MaxAggroRadius, _nearby);
        foreach (var id in _nearby)
        {
            OfferMonster(id, player);
        }
    }

    private void OfferMonster(int monsterId, WorldEntity player)
    {
        var monster = _world.Find(monsterId);
        if (monster == null || !_world.TryAggro(monster.Id, out var aggro))
        {
            return;
        }

        if (!CanOffer(monster, aggro, player))
        {
            return;
        }

        RememberOffer(monster.Id, aggro);
        aggro.Offer(player.Id, AggroRules.DistanceSq(monster.X, monster.Z, player.X, player.Z));
    }

    private void RememberOffer(int monsterId, AggroState aggro)
    {
        if (!_offeredSet.Add(monsterId))
        {
            return;
        }

        aggro.ClearOffer();
        _offered.Add(monsterId);
    }

    private void CommitOffers(List<int> started)
    {
        foreach (var monsterId in _offered)
        {
            CommitOffer(monsterId, started);
        }
    }

    private void CommitOffer(int monsterId, List<int> started)
    {
        if (!_world.TryAggro(monsterId, out var aggro) || aggro.CandidateId == 0)
        {
            return;
        }

        aggro.Chase(aggro.CandidateId);
        started.Add(monsterId);
    }

    private static bool CanOffer(WorldEntity monster, AggroState aggro, WorldEntity player)
    {
        return monster.Kind == EntityKind.Monster
            && AggroRules.IsIdleMonster(monster, aggro)
            && AggroRules.InAggroRange(monster, player);
    }
}
