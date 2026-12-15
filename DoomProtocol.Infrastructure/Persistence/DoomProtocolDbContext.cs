using DoomProtocol.Domain.Players;
using DoomProtocol.Domain.Challenges;
using Microsoft.EntityFrameworkCore;

namespace DoomProtocol.Infrastructure.Persistence;

public class DoomProtocolDbContext : DbContext
{
    public DoomProtocolDbContext(
        DbContextOptions<DoomProtocolDbContext> options)
        : base(options)
    {
    }

    public DbSet<Player> Players => Set<Player>();

    public DbSet<Challenge> Challenges => Set<Challenge>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(DoomProtocolDbContext).Assembly);
    }
}