using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public static class PlayerRespawnBroadcast
{
    public static void Enqueue(GameBroadcaster broadcaster, PayloadScratch payloads, IReadOnlyList<WorldEntity> respawns)
    {
        foreach (var player in respawns)
        {
            EnqueueOne(broadcaster, payloads, player);
        }
    }

    private static void EnqueueOne(GameBroadcaster broadcaster, PayloadScratch payloads, WorldEntity player)
    {
        broadcaster.EnqueueKnown(player.Id, Opcode.EntitySpawn, payloads.WriteSpawn(player));
        broadcaster.EnqueueKnown(player.Id, Opcode.EntityMove, payloads.WriteMove(player));
    }
}
