using System.Text.Json;

namespace ContinentOfCY.Game;

public static class SpawnConfigLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static SpawnCatalog Load(string path)
    {
        var catalog = SpawnCatalogMapper.FromDto(Parse(Read(path)));
        SpawnConfigValidator.Validate(catalog);
        return catalog;
    }

    private static string Read(string path)
    {
        if (!File.Exists(path))
        {
            throw new SpawnConfigException($"Spawn config file was not found: {path}");
        }

        return File.ReadAllText(path);
    }

    private static SpawnFileDto Parse(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<SpawnFileDto>(json, JsonOptions)
                ?? throw new SpawnConfigException("Spawn config JSON was empty.");
        }
        catch (JsonException ex)
        {
            throw new SpawnConfigException($"Spawn config JSON is invalid: {ex.Message}");
        }
    }
}
