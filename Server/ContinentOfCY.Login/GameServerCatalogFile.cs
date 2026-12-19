using System.Text.Json;

namespace ContinentOfCY.Login;

public static class GameServerCatalogFile
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static GameServerCatalogDto Read(string path)
    {
        return Parse(ReadText(path));
    }

    private static string ReadText(string path)
    {
        if (!File.Exists(path))
        {
            throw new GameServerCatalogException($"Game Server catalog was not found: {path}");
        }

        return File.ReadAllText(path);
    }

    private static GameServerCatalogDto Parse(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<GameServerCatalogDto>(json, JsonOptions)
                ?? throw new GameServerCatalogException("Game Server catalog JSON was empty.");
        }
        catch (JsonException ex)
        {
            throw new GameServerCatalogException($"Game Server catalog JSON is invalid: {ex.Message}");
        }
    }
}
