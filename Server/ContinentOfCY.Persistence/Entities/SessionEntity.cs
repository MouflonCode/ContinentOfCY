namespace ContinentOfCY.Persistence.Entities;

public sealed class SessionEntity
{
    public string Token { get; set; } = string.Empty;
    public int AccountId { get; set; }
    public DateTime ExpiresUtc { get; set; }
}
