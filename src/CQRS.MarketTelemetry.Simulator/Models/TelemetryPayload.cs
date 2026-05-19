namespace CQRS.MarketTelemetry.Simulator.Models;

public sealed record TelemetryPayload(
    string AssetSymbol,
    decimal Price,
    decimal RsiValue);
