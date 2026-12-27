using System.Text.Json;

namespace ContinentOfCY.Game;

internal static class GameConfigJson
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static GameConfigDto Parse(string path)
    {
        try
        {
            return JsonSerializer.Deserialize<GameConfigDto>(Read(path), JsonOptions)
                ?? throw new GameConfigException("Game config JSON was empty.");
        }
        catch (JsonException ex)
        {
            throw new GameConfigException($"Game config JSON is invalid: {ex.Message}");
        }
    }

    private static string Read(string path)
    {
        if (!File.Exists(path))
        {
            throw new GameConfigException($"Game config file was not found: {path}");
        }

        return File.ReadAllText(path);
    }
}
