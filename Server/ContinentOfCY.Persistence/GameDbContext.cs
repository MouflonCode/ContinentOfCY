using ContinentOfCY.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContinentOfCY.Persistence;

public sealed class GameDbContext : DbContext
{
    public GameDbContext(DbContextOptions<GameDbContext> options) : base(options)
    {
    }

    public DbSet<AccountEntity> Accounts => Set<AccountEntity>();
    public DbSet<CharacterEntity> Characters => Set<CharacterEntity>();
    public DbSet<SessionEntity> Sessions => Set<SessionEntity>();
    public DbSet<EnterTicketEntity> EnterTickets => Set<EnterTicketEntity>();
    public DbSet<GameServerEntity> GameServers => Set<GameServerEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccountEntity>().HasIndex(x => x.Username).IsUnique();
        modelBuilder.Entity<CharacterEntity>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<SessionEntity>().HasKey(x => x.Token);
        modelBuilder.Entity<EnterTicketEntity>().HasKey(x => x.Token);
        modelBuilder.Entity<GameServerEntity>().HasKey(x => x.Key);
    }
}
