using CQRS.MarketTelemetry.Domain.Enums;

namespace CQRS.MarketTelemetry.Domain.Entities;

public sealed class MarketSnapshot
{
    public Guid Id { get; private set; }
    public string AssetSymbol { get; private set; }
    public decimal Price { get; private set; }
    public decimal RsiValue { get; private set; }
    public DateTimeOffset Timestamp { get; private set; }
    public MarketAction CalculatedAction { get; private set; }

    // private constructor for EF Core
    private MarketSnapshot() { AssetSymbol = string.Empty; }

    private MarketSnapshot(string assetSymbol, decimal price, decimal rsiValue)
    {
        Id = Guid.NewGuid();
        AssetSymbol = assetSymbol;
        Price = price;
        RsiValue = rsiValue;
        Timestamp = DateTimeOffset.UtcNow;
        CalculatedAction = MarketAction.Hold;
    }

    public static MarketSnapshot Create(string assetSymbol, decimal price, decimal rsiValue)
    {
        return new MarketSnapshot(assetSymbol, price, rsiValue);
    }

    public void EvaluateMarketCondition(decimal buyThreshold, decimal sellThreshold)
    {
        if (RsiValue <= buyThreshold)
            CalculatedAction = MarketAction.Buy;
        else if (RsiValue >= sellThreshold)
            CalculatedAction = MarketAction.Sell;
        else
            CalculatedAction = MarketAction.Hold;
    }
}
