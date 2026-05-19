using CQRS.MarketTelemetry.Domain.Entities;
using CQRS.MarketTelemetry.Domain.Interfaces;
using CQRS.MarketTelemetry.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CQRS.MarketTelemetry.Infrastructure.Repositories;

internal sealed class SnapshotRepository : ISnapshotRepository
{
    private readonly ApplicationDbContext _dbContext;

    public SnapshotRepository(ApplicationDbContext dbContext)
        => _dbContext = dbContext;

    public async Task AddAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default)
    {
        await _dbContext.MarketSnapshots.AddAsync(snapshot, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<MarketSnapshot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _dbContext.MarketSnapshots
                           .AsNoTracking()
                           .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
}
