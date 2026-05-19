using CQRS.MarketTelemetry.Domain.Entities;

namespace CQRS.MarketTelemetry.Domain.Interfaces;

public interface ISnapshotRepository
{
    Task AddAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default);
    Task<MarketSnapshot?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
