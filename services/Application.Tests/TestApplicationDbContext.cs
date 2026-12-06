using Domain.Abstractions.DataAccess;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Tests;

internal sealed class TestApplicationDbContext : DbContext, IApplicationDbContext
{
    public DbSet<Account> Accounts { get; init; } = null!;
    public DbSet<Match> Matches { get; init; } = null!;
    public DbSet<Participant> Participants { get; init; } = null!;
    public DbSet<Role> Roles { get; init; } = null!;
    public DbSet<Story> Stories { get; init; } = null!;
    public DbSet<StoryPoint> StoryPoints { get; init; } = null!;

    public TestApplicationDbContext(DbContextOptions<TestApplicationDbContext> options)
        : base(options)
    {
    }

    public static TestApplicationDbContext CreateInMemory()
    {
        var options = new DbContextOptionsBuilder<TestApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;

        return new TestApplicationDbContext(options);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>().HasKey(a => a.AccountId);
        modelBuilder.Entity<Match>().HasKey(m => m.MatchId);
        modelBuilder.Entity<Role>().HasKey(r => r.RoleId);
        modelBuilder.Entity<Story>().HasKey(s => s.StoryId);
        modelBuilder.Entity<Participant>().HasKey(p => new { p.MatchId, p.AccountId });
        modelBuilder.Entity<StoryPoint>().HasKey(sp => new { sp.StoryId, sp.AccountId });
    }
}
