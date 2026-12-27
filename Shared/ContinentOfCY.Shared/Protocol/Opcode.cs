namespace ContinentOfCY.Shared.Protocol
{
    public enum Opcode : ushort
    {
        RegisterRequest = 1,
        LoginRequest = 2,
        AuthResponse = 3,
        GameServerListRequest = 4,
        GameServerListResponse = 5,
        CharacterListRequest = 6,
        CharacterListResponse = 7,
        CreateCharacterRequest = 8,
        CreateCharacterResponse = 9,
        EnterWorldRequest = 10,
        EnterWorldResponse = 11,
        JoinWorldRequest = 12,
        JoinWorldResponse = 13,
        MoveIntent = 14,
        AttackIntent = 15,
        ChatSend = 16,
        EntitySpawn = 17,
        EntityDespawn = 18,
        EntityMove = 19,
        CombatEvent = 20,
        ChatBroadcast = 21,
        Heartbeat = 22,
        StopMove = 23,
        WeaponStanceIntent = 24,
        ProjectileEvent = 25,
        ExperienceEvent = 26
    }
}
