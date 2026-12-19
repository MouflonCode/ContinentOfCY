using ContinentOfCY.Login;
using ContinentOfCY.Persistence;

var connectionString = Env.Get(
    "CY_DB",
    "Host=127.0.0.1;Port=5432;Database=continentofcy;Username=cy;Password=cy");
var port = Env.GetInt("LOGIN_PORT", 7100);

await DatabaseBootstrap.EnsureCreatedAsync(connectionString, CancellationToken.None);
var auth = new AuthService(connectionString);
var characters = new CharacterDirectory(connectionString);
var handler = new LoginClientHandler(auth, characters, GameServerCatalog.Load());
var host = new LoginHost(handler, port);
await host.RunAsync(CancellationToken.None);
