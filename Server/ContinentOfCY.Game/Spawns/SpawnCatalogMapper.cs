namespace ContinentOfCY.Game;

internal static class SpawnCatalogMapper
{
    public static SpawnCatalog FromDto(SpawnFileDto dto)
    {
        var catalog = new SpawnCatalog();
        foreach (var map in dto.Maps ?? [])
        {
            catalog.Maps.Add(MapFromDto(map));
        }

        return catalog;
    }

    private static MapSpawns MapFromDto(MapSpawnsDto dto)
    {
        var map = new MapSpawns { Id = dto.Id ?? string.Empty };
        foreach (var spawn in dto.Spawns ?? [])
        {
            map.Spawns.Add(PointFromDto(spawn));
        }

        return map;
    }

    private static SpawnPoint PointFromDto(SpawnPointDto dto)
    {
        return new SpawnPoint
        {
            Id = dto.Id ?? string.Empty,
            X = dto.X,
            Z = dto.Z,
            Count = dto.Count,
            Radius = dto.Radius,
            RoamRadius = dto.RoamRadius,
            Enemy = EnemyFromDto(dto.Enemy)
        };
    }

    private static EnemyAttributes EnemyFromDto(EnemyAttributesDto? dto)
    {
        if (dto == null)
        {
            var empty = new EnemyAttributes();
            EnemyDefaults.Fill(empty);
            return empty;
        }

        var enemy = new EnemyAttributes
        {
            Name = dto.Name ?? string.Empty,
            Level = dto.Level,
            MaxHp = dto.MaxHp,
            MaxMp = dto.MaxMp,
            BaseAttack = dto.BaseAttack,
            DamageRate = dto.DamageRate,
            Defense = dto.Defense,
            DefenseRate = dto.DefenseRate,
            MagicDefense = dto.MagicDefense,
            ItemRate = dto.ItemRate,
            MoneyRate = dto.MoneyRate,
            AggroRadius = dto.AggroRadius,
            LeashRadius = dto.LeashRadius,
            HomeRadius = dto.HomeRadius,
            MoveSpeed = dto.MoveSpeed
        };
        EnemyDefaults.Fill(enemy);
        return enemy;
    }
}
