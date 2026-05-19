using CQRS.MarketTelemetry.Domain.Entities;
using CQRS.MarketTelemetry.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CQRS.MarketTelemetry.Infrastructure.Persistence;

public sealed class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<MarketSnapshot> MarketSnapshots => Set<MarketSnapshot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
