using ContinentOfCY.Shared.Messages;

namespace ContinentOfCY.Login;

public static class GameServerCatalog
{
    public static List<GameServerInfo> Load()
    {
        var catalog = GameServerCatalogFile.Read(GameServerCatalogPath.Resolve());
        GameServerCatalogValidator.Validate(catalog);
        return GameServerCatalogMapper.ToInfo(catalog);
    }
}
