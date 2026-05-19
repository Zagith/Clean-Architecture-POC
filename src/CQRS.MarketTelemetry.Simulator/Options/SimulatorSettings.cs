namespace CQRS.MarketTelemetry.Simulator.Options;

public sealed class SimulatorSettings
{
    public const string SectionName = "SimulatorSettings";

    public bool Enabled { get; init; }

    public string ApiBaseUrl { get; init; } = string.Empty;

    public int IntervalSeconds { get; init; } = 10;

    public string Assets { get; init; } = "BTCUSDT,ETHUSDT,SOLUSDT";
}
