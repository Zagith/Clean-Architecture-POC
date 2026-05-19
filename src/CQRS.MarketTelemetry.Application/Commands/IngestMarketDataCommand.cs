using MediatR;

namespace CQRS.MarketTelemetry.Application.Commands;

public sealed record IngestMarketDataCommand(
    string AssetSymbol,
    decimal Price,
    decimal RsiValue
) : IRequest;
