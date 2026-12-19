using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Protocol;

namespace ContinentOfCY.Game;

public sealed class GameLoop
{
    private readonly GameWorld _world;
    private readonly GameBroadcaster _broadcaster;

    public GameLoop(GameWorld world, GameBroadcaster broadcaster)
    {
        _world = world;
        _broadcaster = broadcaster;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        const float delta = 0.1f;
        while (!cancellationToken.IsCancellationRequested)
        {
            foreach (var entity in _world.Snapshot())
            {
                if (!MovementTicker.Step(entity, delta))
                {
                    continue;
                }

                var move = new EntityMove { EntityId = entity.Id, X = entity.X, Z = entity.Z };
                await _broadcaster.SendNearbyAsync(entity, Opcode.EntityMove, move.ToPayload(), cancellationToken);
            }

            await Task.Delay(TimeSpan.FromSeconds(delta), cancellationToken);
        }
    }
}
