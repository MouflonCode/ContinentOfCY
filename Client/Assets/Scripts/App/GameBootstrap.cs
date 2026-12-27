using System.Threading.Tasks;
using ContinentOfCY.Shared.Combat;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Protocol;
using UnityEngine;
using CharacterInfo = ContinentOfCY.Shared.Messages.CharacterInfo;

public sealed class GameBootstrap : MonoBehaviour
{
    private MainThreadQueue _queue;
    private LoginView _loginView;
    private HudView _hud;
    private WorldView _world;
    private ClickInput _input;
    private FollowCamera _camera;
    private MoveStick _stick;
    private CombatPresenter _combat;
    private LocalLifeView _life;
    private PresentationTester _tester;
    private CyConnection _login;
    private CyConnection _game;
    private readonly LoginPacketRouter _loginRouter = new LoginPacketRouter();
    private readonly GamePacketRouter _gameRouter = new GamePacketRouter();
    private string _sessionToken = string.Empty;
    private string _gameServerKey = string.Empty;

    private async void Start()
    {
        FramePacing.Apply();
        BuildScene();
        BindUi();
        BindRouters();
        await ConnectLoginAsync();
    }

    private void OnDestroy()
    {
        CloseConnections();
    }

    private void OnApplicationQuit()
    {
        CloseConnections();
    }

    private void BuildScene()
    {
        _queue = gameObject.AddComponent<MainThreadQueue>();
        _loginView = gameObject.AddComponent<LoginView>();
        _hud = gameObject.AddComponent<HudView>();
        _world = gameObject.AddComponent<WorldView>();
        _input = gameObject.AddComponent<ClickInput>();
        _camera = gameObject.AddComponent<FollowCamera>();
        _stick = gameObject.AddComponent<MoveStick>();
        gameObject.AddComponent<FloatingCombatTextManager>();
        _combat = gameObject.AddComponent<CombatPresenter>();
        _tester = gameObject.AddComponent<PresentationTester>();
        _life = new LocalLifeView(_world, _hud, _input, _stick, _camera);
        CreateWorldObjects();
    }

    private void BindUi()
    {
        _loginView.AuthRequested += OnAuthRequested;
        _loginView.ServerChosen += OnServerChosen;
        _loginView.CharacterCreateRequested += OnCharacterCreate;
        _loginView.CharacterChosen += OnCharacterChosen;
        _hud.ChatSubmitted += OnChatSubmitted;
        _hud.StanceChosen += OnStanceChosen;
        _input.MoveRequested += OnMoveRequested;
        _input.StopRequested += OnStopRequested;
        _input.AttackRequested += OnAttackRequested;
        _input.World = _world;
        _input.WorldCamera = Camera.main;
        _input.FollowCamera = _camera;
        _input.Hud = _hud;
        _input.MoveStick = _stick;
        _combat.World = _world;
        _tester.World = _world;
        _tester.Login = _loginView;
        _tester.Combat = _combat;
        _tester.Hud = _hud;
        _hud.World = _world;
        _camera.World = _world;
        _camera.WorldCamera = Camera.main;
        _camera.OrbitChanged += _hud.SetCameraOrbit;
        _hud.SetCameraOrbit(_camera.OrbitEnabled);
    }

    private void BindRouters()
    {
        _loginRouter.AuthReceived += HandleAuth;
        _loginRouter.ServersReceived += response => _loginView.ShowServers(response.Servers);
        _loginRouter.CharactersReceived += response => _loginView.ShowCharacters(response.Characters);
        _loginRouter.CharacterCreated += HandleCreate;
        _loginRouter.EnterWorldReceived += response => _ = JoinGameAsync(response);
        _gameRouter.Joined += HandleJoin;
        _gameRouter.Spawned += HandleSpawn;
        _gameRouter.Despawned += HandleDespawn;
        _gameRouter.Moved += move => _world.Move(move);
        _gameRouter.Combat += HandleCombat;
        _gameRouter.Projectile += HandleProjectile;
        _gameRouter.Experience += HandleExperience;
        _gameRouter.Chat += chat => _hud.AddChat(chat);
    }

    private async Task ConnectLoginAsync()
    {
        try
        {
            _login = await CyConnection.ConnectAsync("127.0.0.1", 7100);
            new PacketPump(_login, _queue, _loginRouter.Handle).Start();
            _loginView.SetStatus("Connected to Login Server");
        }
        catch
        {
            _loginView.SetStatus("Login Server unavailable");
        }
    }

    private async void OnAuthRequested(string username, string password, bool register)
    {
        if (register)
        {
            await _login.SendAsync(Opcode.RegisterRequest, new RegisterRequest { Username = username, Password = password }.ToPayload());
            return;
        }

        await _login.SendAsync(Opcode.LoginRequest, new LoginRequest { Username = username, Password = password }.ToPayload());
    }

    private async void OnServerChosen(string serverKey)
    {
        _gameServerKey = serverKey;
        await RequestCharactersAsync();
    }

    private async void OnCharacterCreate(CreateCharacterRequest request)
    {
        request.SessionToken = _sessionToken;
        request.GameServerKey = _gameServerKey;
        await _login.SendAsync(Opcode.CreateCharacterRequest, request.ToPayload());
    }

    private async void OnCharacterChosen(int characterId)
    {
        await _login.SendAsync(Opcode.EnterWorldRequest, new EnterWorldRequest
        {
            SessionToken = _sessionToken,
            GameServerKey = _gameServerKey,
            CharacterId = characterId
        }.ToPayload());
    }

    private async void OnMoveRequested(Vector3 point)
    {
        if (_game == null)
        {
            return;
        }

        _input.ClearLock();
        _world.PredictLocalMove(point);
        await _game.SendAsync(Opcode.MoveIntent, new MoveIntent { X = point.x, Z = point.z }.ToPayload());
    }

    private async void OnStopRequested()
    {
        if (_game == null)
        {
            return;
        }

        _input.ClearLock();
        _world.PredictLocalStop();
        await _game.SendAsync(Opcode.StopMove, new StopMove().ToPayload());
    }

    private async void OnAttackRequested(int targetId, int skillId)
    {
        if (_game == null)
        {
            return;
        }

        _world.NamePlates.SetTarget(targetId);
        var resolved = StandardAttack.Resolve(skillId, _hud.Stance);
        await _game.SendAsync(Opcode.AttackIntent, new AttackIntent { TargetId = targetId, SkillId = resolved }.ToPayload());
    }

    private async void OnStanceChosen(byte stance)
    {
        _world.Look.SetWeaponStance(_world.LocalPlayerId, stance);
        if (_game != null)
        {
            await _game.SendAsync(Opcode.WeaponStanceIntent, new WeaponStanceIntent { Stance = stance }.ToPayload());
        }
    }

    private void HandleProjectile(ProjectileEvent shot)
    {
        _combat.PlayShot(shot);
    }

    private async void OnChatSubmitted(string text)
    {
        if (_game != null)
        {
            await _game.SendAsync(Opcode.ChatSend, new ChatSend { Text = text }.ToPayload());
        }
    }

    private async void HandleAuth(AuthResponse response)
    {
        _loginView.SetStatus(response.Message);
        if (!response.Success)
        {
            return;
        }

        _sessionToken = response.SessionToken;
        await _login.SendAsync(Opcode.GameServerListRequest, new GameServerListRequest { SessionToken = _sessionToken }.ToPayload());
    }

    private async void HandleCreate(CreateCharacterResponse response)
    {
        _loginView.SetStatus(response.Message);
        if (response.Success)
        {
            await RequestCharactersAsync();
        }
    }

    private Task RequestCharactersAsync()
    {
        return _login.SendAsync(Opcode.CharacterListRequest, new CharacterListRequest
        {
            SessionToken = _sessionToken,
            GameServerKey = _gameServerKey
        }.ToPayload());
    }

    private async Task JoinGameAsync(EnterWorldResponse response)
    {
        if (!response.Success)
        {
            _loginView.SetStatus(response.Message);
            return;
        }

        try
        {
            _game = await CyConnection.ConnectAsync(response.Host, response.Port);
            new PacketPump(_game, _queue, _gameRouter.Handle).Start();
            await _game.SendAsync(Opcode.JoinWorldRequest, new JoinWorldRequest { EnterToken = response.EnterToken }.ToPayload());
        }
        catch
        {
            _loginView.SetStatus("Game Server unavailable");
        }
    }

    private void HandleJoin(JoinWorldResponse response)
    {
        if (!response.Success)
        {
            _loginView.SetStatus(response.Message);
            return;
        }

        _world.SetLocalPlayer(response.Character.Id);
        _world.Spawn(LocalSpawn(response.Character));
        _hud.SetIdentity(response.Character.Name);
        _hud.SetHp(100, 100);
        _hud.SetMana(HudVitals.DefaultMana, HudVitals.DefaultMaxMana);
        _hud.SetProgress(response.Character.Level, response.Character.Experience);
        _input.AttackCooldownMs = JoinCooldownMs(response);
        _loginView.Hide();
        _hud.Show();
        _hud.AddSystem("Welcome to Continent Of CY");
        _camera.EnabledInput = true;
        _life.EnterWorld();
    }

    private void HandleSpawn(EntitySpawn spawn)
    {
        _world.Spawn(spawn);
        _life.ApplySpawn(spawn);
    }

    private void HandleDespawn(int entityId)
    {
        _input.DropLockIfTarget(entityId);
        _world.Despawn(entityId);
    }

    private void HandleExperience(ExperienceEvent gain)
    {
        _hud.SetProgress(gain.Level, gain.Experience, gain.ExperienceToNext);
        _hud.AddSystem(ExperienceLine(gain));
        _life.ApplyExperience(gain);
    }

    private static string ExperienceLine(ExperienceEvent gain)
    {
        if (gain.Leveled)
        {
            return "Gained " + gain.Amount + " EXP. Level " + gain.Level;
        }

        return "Gained " + gain.Amount + " EXP";
    }

    private void HandleCombat(CombatEvent combat)
    {
        _world.UpdateHp(combat.TargetId, combat.TargetHp);
        DropDeadLock(combat);
        _life.ApplyCombat(combat);
        _world.NamePlates.RevealCombat(combat.AttackerId, combat.TargetId);
        ShowCombatText(combat);
        _hud.AddCombat(CombatLine(combat));
        _combat.PlayHit(combat);
    }

    private void ShowCombatText(CombatEvent combat)
    {
        if (!_world.TryGetBody(combat.TargetId, out var target))
        {
            return;
        }

        if (!CombatTextMapper.TryMap(combat, _world.LocalPlayerId, target, out var request))
        {
            return;
        }

        CombatTextEvents.Raise(request);
    }

    private void DropDeadLock(CombatEvent combat)
    {
        if (combat.TargetHp > 0)
        {
            return;
        }

        _input.DropLockIfTarget(combat.TargetId);
    }

    private static string CombatLine(CombatEvent combat)
    {
        if (combat.Damage <= 0)
        {
            return "Miss " + combat.TargetId;
        }

        return "Hit " + combat.TargetId + " for " + combat.Damage;
    }

    private static int JoinCooldownMs(JoinWorldResponse response)
    {
        return response.AttackCooldownMs > 0 ? response.AttackCooldownMs : CombatTiming.DefaultAttackCooldownMs;
    }

    private static EntitySpawn LocalSpawn(CharacterInfo character)
    {
        return new EntitySpawn
        {
            EntityId = character.Id,
            Kind = EntityKind.Player,
            Name = character.Name,
            X = character.X,
            Z = character.Z,
            Hp = 100,
            MaxHp = 100,
            Gender = character.Gender,
            Skin = character.Skin,
            EyeColor = character.EyeColor,
            HairColor = character.HairColor,
            HairStyle = character.HairStyle,
            Yaw = 0f
        };
    }

    private void CloseConnections()
    {
        Close(ref _game);
        Close(ref _login);
    }

    private static void Close(ref CyConnection connection)
    {
        if (connection == null)
        {
            return;
        }

        connection.Dispose();
        connection = null;
    }

    private static void CreateWorldObjects()
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(20f, 1f, 20f);
        PlaceholderLook.ApplyGround(ground);
        GroundMarks.Create();
        PlaceholderTown.Create();
        PlaceholderWalls.Create();
        if (Camera.main == null)
        {
            return;
        }

        Camera.main.transform.position = new Vector3(0f, 14f, -12f);
        Camera.main.transform.LookAt(new Vector3(0f, 1f, 0f));
    }
}
