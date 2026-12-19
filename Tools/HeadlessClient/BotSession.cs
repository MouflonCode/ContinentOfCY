using System.Net.Sockets;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Net;
using ContinentOfCY.Shared.Protocol;

namespace HeadlessClient;

public sealed class BotSession
{
    private readonly BotOptions _options;
    private readonly int _index;
    private string _gameServerKey = string.Empty;

    public BotSession(BotOptions options, int index)
    {
        _options = options;
        _index = index;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var username = $"bot{_index}";
        using var login = await ConnectAsync(_options.LoginHost, _options.LoginPort, cancellationToken);
        var auth = await AuthenticateAsync(login, username, cancellationToken);
        if (!auth.Success)
        {
            Console.WriteLine($"{username} auth failed: {auth.Message}");
            return;
        }

        var server = await ChooseServerAsync(login, auth.SessionToken, cancellationToken);
        if (server == null)
        {
            Console.WriteLine($"{username} found no live Game Server");
            return;
        }

        _gameServerKey = server.Key;
        var character = await EnsureCharacterAsync(login, auth.SessionToken, username, cancellationToken);
        var enter = await EnterAsync(login, auth.SessionToken, character.Id, cancellationToken);
        if (!enter.Success)
        {
            Console.WriteLine($"{username} enter failed: {enter.Message}");
            return;
        }

        using var game = await ConnectAsync(enter.Host, enter.Port, cancellationToken);
        await game.SendAsync(Opcode.JoinWorldRequest, new JoinWorldRequest { EnterToken = enter.EnterToken }.ToPayload(), cancellationToken);
        var joined = await WaitForAsync(game, Opcode.JoinWorldResponse, cancellationToken);
        if (joined == null || !JoinWorldResponse.FromPayload(joined.Value.Payload).Success)
        {
            Console.WriteLine($"{username} join failed");
            return;
        }

        Console.WriteLine($"{username} joined");
        await PlayAsync(game, cancellationToken);
    }

    private async Task<AuthResponse> AuthenticateAsync(TcpGameConnection login, string username, CancellationToken cancellationToken)
    {
        await login.SendAsync(
            Opcode.RegisterRequest,
            new RegisterRequest { Username = username, Password = _options.Password }.ToPayload(),
            cancellationToken);
        var register = AuthResponse.FromPayload((await WaitForAsync(login, Opcode.AuthResponse, cancellationToken))!.Value.Payload);
        if (register.Success)
        {
            return register;
        }

        await login.SendAsync(
            Opcode.LoginRequest,
            new LoginRequest { Username = username, Password = _options.Password }.ToPayload(),
            cancellationToken);
        return AuthResponse.FromPayload((await WaitForAsync(login, Opcode.AuthResponse, cancellationToken))!.Value.Payload);
    }

    private async Task<GameServerInfo?> ChooseServerAsync(TcpGameConnection login, string token, CancellationToken cancellationToken)
    {
        await login.SendAsync(
            Opcode.GameServerListRequest,
            new GameServerListRequest { SessionToken = token }.ToPayload(),
            cancellationToken);
        var list = GameServerListResponse.FromPayload((await WaitForAsync(login, Opcode.GameServerListResponse, cancellationToken))!.Value.Payload);
        return list.Servers.FirstOrDefault(x => x.Name == _options.GameServerName) ?? list.Servers.FirstOrDefault();
    }

    private async Task<CharacterInfo> EnsureCharacterAsync(
        TcpGameConnection login,
        string token,
        string username,
        CancellationToken cancellationToken)
    {
        await login.SendAsync(
            Opcode.CharacterListRequest,
            new CharacterListRequest { SessionToken = token, GameServerKey = _gameServerKey }.ToPayload(),
            cancellationToken);
        var list = CharacterListResponse.FromPayload((await WaitForAsync(login, Opcode.CharacterListResponse, cancellationToken))!.Value.Payload);
        if (list.Characters.Count > 0)
        {
            return list.Characters[0];
        }

        await login.SendAsync(
            Opcode.CreateCharacterRequest,
            new CreateCharacterRequest
            {
                SessionToken = token,
                GameServerKey = _gameServerKey,
                Name = username,
                Gender = (byte)(_index % 2),
                Skin = 1,
                EyeColor = 1,
                HairColor = 1,
                HairStyle = 0
            }.ToPayload(),
            cancellationToken);
        var created = CreateCharacterResponse.FromPayload((await WaitForAsync(login, Opcode.CreateCharacterResponse, cancellationToken))!.Value.Payload);
        return created.Character;
    }

    private async Task<EnterWorldResponse> EnterAsync(
        TcpGameConnection login,
        string token,
        int characterId,
        CancellationToken cancellationToken)
    {
        await login.SendAsync(
            Opcode.EnterWorldRequest,
            new EnterWorldRequest
            {
                SessionToken = token,
                GameServerKey = _gameServerKey,
                CharacterId = characterId
            }.ToPayload(),
            cancellationToken);
        return EnterWorldResponse.FromPayload((await WaitForAsync(login, Opcode.EnterWorldResponse, cancellationToken))!.Value.Payload);
    }

    private async Task PlayAsync(TcpGameConnection game, CancellationToken cancellationToken)
    {
        var random = new Random(_index);
        while (!cancellationToken.IsCancellationRequested)
        {
            var x = (float)(random.NextDouble() * 10 - 5);
            var z = (float)(random.NextDouble() * 10 - 5);
            await game.SendAsync(Opcode.MoveIntent, new MoveIntent { X = x, Z = z }.ToPayload(), cancellationToken);
            await game.SendAsync(Opcode.AttackIntent, new AttackIntent { TargetId = 1_000_000, SkillId = 0 }.ToPayload(), cancellationToken);
            await game.SendAsync(Opcode.ChatSend, new ChatSend { Text = $"bot {_index} online" }.ToPayload(), cancellationToken);
            await DrainAsync(game, cancellationToken);
            await Task.Delay(1000, cancellationToken);
        }
    }

    private static async Task DrainAsync(TcpGameConnection game, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(50);
        try
        {
            while (await game.ReceiveAsync(timeout.Token) != null)
            {
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    private static async Task<TcpGameConnection> ConnectAsync(string host, int port, CancellationToken cancellationToken)
    {
        var client = new TcpClient();
        await client.ConnectAsync(host, port, cancellationToken);
        return new TcpGameConnection(client);
    }

    private static async Task<PacketFrame?> WaitForAsync(TcpGameConnection connection, Opcode opcode, CancellationToken cancellationToken)
    {
        while (true)
        {
            var frame = await connection.ReceiveAsync(cancellationToken);
            if (frame == null || frame.Value.Opcode == opcode)
            {
                return frame;
            }
        }
    }
}
