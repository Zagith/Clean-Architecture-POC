namespace CQRS.MarketTelemetry.Application.Options;

public sealed class TradingRulesOptions
{
    public const string SectionName = "TradingRules";

    public decimal RsiBuyThreshold { get; init; }
    public decimal RsiSellThreshold { get; init; }
}
