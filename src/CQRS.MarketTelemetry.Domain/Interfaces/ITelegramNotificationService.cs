using CQRS.MarketTelemetry.Domain.Entities;

namespace CQRS.MarketTelemetry.Domain.Interfaces;

public interface ITelegramNotificationService
{
    Task SendAlertAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default);
}
