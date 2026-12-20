using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;
using ContinentOfCY.Shared.World;

namespace HeadlessClient;

public sealed class BotPlay
{
    private readonly BotOptions _options;
    private readonly int _index;
    private float _goalX;
    private float _goalZ;
    private int _goalTicks;

    public BotPlay(BotOptions options, int index)
    {
        _options = options;
        _index = index;
    }

    public async Task RunAsync(TcpGameConnection game, CancellationToken cancellationToken)
    {
        var random = new Random(_index);
        while (!cancellationToken.IsCancellationRequested)
        {
            await ActAsync(game, random, cancellationToken);
            await Task.Delay(1000, cancellationToken);
        }
    }

    private async Task ActAsync(TcpGameConnection game, Random random, CancellationToken cancellationToken)
    {
        PickGoal(random);
        await game.SendAsync(Opcode.MoveIntent, new MoveIntent { X = _goalX, Z = _goalZ }.ToPayload(), cancellationToken);
        await game.SendAsync(Opcode.AttackIntent, new AttackIntent { TargetId = 1_000_000, SkillId = 0 }.ToPayload(), cancellationToken);
        await ChatAsync(game, cancellationToken);
    }

    private async Task ChatAsync(TcpGameConnection game, CancellationToken cancellationToken)
    {
        if (!_options.Chat)
        {
            return;
        }

        await game.SendAsync(Opcode.ChatSend, new ChatSend { Text = $"bot {_index} online" }.ToPayload(), cancellationToken);
    }

    private void PickGoal(Random random)
    {
        if (_goalTicks > 0)
        {
            _goalTicks--;
            return;
        }

        _goalX = WalkPoint(random, _options.WalkOriginX);
        _goalZ = WalkPoint(random, _options.WalkOriginZ);
        _goalTicks = Math.Max(1, _options.WalkHoldSeconds) - 1;
    }

    private float WalkPoint(Random random, float origin)
    {
        var value = WalkAxis(random, origin, _options.WalkRadius);
        return _options.KeepInTown ? ClampTown(value) : value;
    }

    private static float WalkAxis(Random random, float origin, float radius)
    {
        var span = Math.Max(0f, radius);
        return origin + (float)(random.NextDouble() * (span * 2) - span);
    }

    private static float ClampTown(float value)
    {
        return Math.Clamp(value, TownBounds.Min, TownBounds.Max);
    }
}
