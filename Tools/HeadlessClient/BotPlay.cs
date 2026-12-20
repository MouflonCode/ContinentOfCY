using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace HeadlessClient;

public sealed class BotPlay
{
    private readonly BotOptions _options;
    private readonly int _index;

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
        var x = WalkAxis(random, _options.WalkOriginX);
        var z = WalkAxis(random, _options.WalkOriginZ);
        await game.SendAsync(Opcode.MoveIntent, new MoveIntent { X = x, Z = z }.ToPayload(), cancellationToken);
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

    private static float WalkAxis(Random random, float origin)
    {
        return origin + (float)(random.NextDouble() * 10 - 5);
    }
}
