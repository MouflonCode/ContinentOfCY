namespace ContinentOfCY.Persistence.Entities;

public sealed class EnterTicketEntity
{
    public string Token { get; set; } = string.Empty;
    public int AccountId { get; set; }
    public int CharacterId { get; set; }
    public string GameServerKey { get; set; } = string.Empty;
    public DateTime ExpiresUtc { get; set; }
}
