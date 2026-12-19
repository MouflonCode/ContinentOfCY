using System;
using ContinentOfCY.Shared.Messages;
using ContinentOfCY.Shared.Protocol;

public sealed class GamePacketRouter
{
    public event Action<JoinWorldResponse> Joined;
    public event Action<EntitySpawn> Spawned;
    public event Action<int> Despawned;
    public event Action<EntityMove> Moved;
    public event Action<CombatEvent> Combat;
    public event Action<ProjectileEvent> Projectile;
    public event Action<ChatBroadcast> Chat;

    public void Handle(PacketFrame frame)
    {
        switch (frame.Opcode)
        {
            case Opcode.JoinWorldResponse:
                Joined?.Invoke(JoinWorldResponse.FromPayload(frame.Payload));
                break;
            case Opcode.EntitySpawn:
                Spawned?.Invoke(EntitySpawn.FromPayload(frame.Payload));
                break;
            case Opcode.EntityDespawn:
                Despawned?.Invoke(EntityDespawn.FromPayload(frame.Payload).EntityId);
                break;
            case Opcode.EntityMove:
                Moved?.Invoke(EntityMove.FromPayload(frame.Payload));
                break;
            case Opcode.CombatEvent:
                Combat?.Invoke(CombatEvent.FromPayload(frame.Payload));
                break;
            case Opcode.ProjectileEvent:
                Projectile?.Invoke(ProjectileEvent.FromPayload(frame.Payload));
                break;
            case Opcode.ChatBroadcast:
                Chat?.Invoke(ChatBroadcast.FromPayload(frame.Payload));
                break;
        }
    }
}
