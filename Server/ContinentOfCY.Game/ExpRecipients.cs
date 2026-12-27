using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Progress;

namespace ContinentOfCY.Game;

public sealed class ExpRecipients
{
    private readonly List<int> _partyIds = new();

    public void Collect(GameWorld world, WorldEntity monster, IExpParties parties, List<WorldEntity> into)
    {
        into.Clear();
        if (monster.LastHitPlayerId == 0)
        {
            return;
        }

        if (parties.TryCopyMembers(monster.LastHitPlayerId, _partyIds))
        {
            AddParty(world, monster, into);
            return;
        }

        AddLiving(world, monster.LastHitPlayerId, into);
    }

    private void AddParty(GameWorld world, WorldEntity monster, List<WorldEntity> into)
    {
        foreach (var memberId in _partyIds)
        {
            AddNearby(world, monster, memberId, into);
        }
    }

    private static void AddNearby(GameWorld world, WorldEntity monster, int memberId, List<WorldEntity> into)
    {
        var member = Living(world, memberId);
        if (member != null && InShareRange(monster, member))
        {
            into.Add(member);
        }
    }

    private static void AddLiving(GameWorld world, int playerId, List<WorldEntity> into)
    {
        var player = Living(world, playerId);
        if (player != null)
        {
            into.Add(player);
        }
    }

    private static WorldEntity? Living(GameWorld world, int playerId)
    {
        var player = world.Find(playerId);
        return IsLiving(player) ? player : null;
    }

    private static bool IsLiving(WorldEntity? player)
    {
        if (player == null || player.Kind != EntityKind.Player)
        {
            return false;
        }

        return player.Present && player.Hp > 0;
    }

    private static bool InShareRange(WorldEntity monster, WorldEntity member)
    {
        var dx = monster.X - member.X;
        var dz = monster.Z - member.Z;
        return (dx * dx) + (dz * dz) <= PartyExpShare.Radius * PartyExpShare.Radius;
    }
}
