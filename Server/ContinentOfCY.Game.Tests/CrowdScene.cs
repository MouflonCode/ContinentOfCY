using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;
using Xunit;

namespace ContinentOfCY.Game.Tests;

internal sealed class CrowdScene : IDisposable
{
    private readonly List<LoopbackLink> _links = new();

    public CrowdScene()
        : this(new SpawnCatalog())
    {
    }

    public CrowdScene(SpawnCatalog catalog)
    {
        World = new GameWorld(catalog);
        Observers = new ObserverBook();
        Moves = new MoveRelay(World, Observers);
        Aoi = new AoiService(World, Observers, Moves);
        Broadcaster = new GameBroadcaster(World, Observers);
        Payloads = new PayloadScratch();
    }

    public GameWorld World { get; }
    public ObserverBook Observers { get; }
    public MoveRelay Moves { get; }
    public AoiService Aoi { get; }
    public GameBroadcaster Broadcaster { get; }
    public PayloadScratch Payloads { get; }
    public List<GameSession> Sessions { get; } = new();

    public GameSession AddPlayer(int id, float x, float z)
    {
        var link = LoopbackLink.Open();
        _links.Add(link);
        var entity = World.AddPlayer(Hero(id, x, z));
        var session = new GameSession(link.Connection, entity, id);
        World.Attach(session);
        Sessions.Add(session);
        Links[session] = link;
        return session;
    }

    public Dictionary<GameSession, LoopbackLink> Links { get; } = new();

    public void Sync()
    {
        Aoi.Sync(Sessions);
    }

    public void Pin(GameSession session, int targetId)
    {
        AssertLock(session).TargetId = targetId;
        AssertLock(session).Active = true;
    }

    public async Task DrainAsync(GameSession session)
    {
        await SessionSend.FlushAsync(session, CancellationToken.None);
        await DrainClientAsync(Links[session]);
    }

    public async Task DrainAllAsync()
    {
        foreach (var session in Sessions)
        {
            await DrainAsync(session);
        }
    }

    public async Task<List<PacketFrame>> ReadPendingAsync(GameSession session)
    {
        await SessionSend.FlushAsync(session, CancellationToken.None);
        return await ReadAvailableAsync(Links[session]);
    }

    public void Dispose()
    {
        foreach (var link in _links)
        {
            link.Dispose();
        }
    }

    private CombatLock AssertLock(GameSession session)
    {
        Assert.True(World.Locks.TryGet(session.Entity, out var combatLock));
        return combatLock;
    }

    private static CharacterInfo Hero(int id, float x, float z)
    {
        return new CharacterInfo { Id = id, Name = "Hero" + id, X = x, Z = z };
    }

    private static async Task DrainClientAsync(LoopbackLink link)
    {
        await ReadAvailableAsync(link);
    }

    private static async Task<List<PacketFrame>> ReadAvailableAsync(LoopbackLink link)
    {
        var frames = new List<PacketFrame>();
        while (await TryReadAsync(link) is { } frame)
        {
            frames.Add(frame);
        }

        return frames;
    }

    private static async Task<PacketFrame?> TryReadAsync(LoopbackLink link)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromMilliseconds(40));
        try
        {
            return await link.Client.ReceiveAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            return null;
        }
    }
}
