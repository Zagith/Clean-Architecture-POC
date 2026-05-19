using System.Net.Http.Json;
using CQRS.MarketTelemetry.Simulator.Models;
using CQRS.MarketTelemetry.Simulator.Options;
using Microsoft.Extensions.Options;

namespace CQRS.MarketTelemetry.Simulator;

public sealed class SimulatorWorker : BackgroundService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly SimulatorSettings _settings;
    private readonly ILogger<SimulatorWorker> _logger;
    private readonly Random _rng = new();
    private readonly string[] _assets;

    public SimulatorWorker(
        IHttpClientFactory httpClientFactory,
        IOptions<SimulatorSettings> settings,
        ILogger<SimulatorWorker> logger)
    {
        _httpClientFactory = httpClientFactory;
        _settings = settings.Value;
        _logger = logger;
        _assets = string.IsNullOrWhiteSpace(_settings.Assets)
            ? ["BTCUSDT"]
            : _settings.Assets.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {

        if (!_settings.Enabled)
        {
            _logger.LogInformation("Simulator disabled, waiting for manual requests.");
            return;
        }

        _logger.LogInformation(
            "Simulator active. Base URL: {BaseUrl} | Target: {Endpoint} | Interval: {Interval}s",
            _settings.ApiBaseUrl,
            "api/webhooks/telemetry",
            _settings.IntervalSeconds);

        using var client = _httpClientFactory.CreateClient("TelemetryApi");

        while (!stoppingToken.IsCancellationRequested)
        {
            var payload = BuildPayload();

            try
            {
                var response = await client.PostAsJsonAsync(
                    "api/webhooks/telemetry",
                    payload,
                    stoppingToken);

                if (response.IsSuccessStatusCode)
                    _logger.LogInformation(
                        "[{Asset}] Price={Price:F2} RSI={Rsi:F1} → {Status}",
                        payload.AssetSymbol, payload.Price, payload.RsiValue,
                        (int)response.StatusCode);
                else
                    _logger.LogWarning(
                        "[{Asset}] Non-2xx response: {Status}",
                        payload.AssetSymbol, (int)response.StatusCode);
            }
            catch (HttpRequestException ex)
            {
                // Do not crash the worker on transient network errors
                _logger.LogWarning("HTTP Error: {Message}", ex.Message);
            }

            await Task.Delay(
                TimeSpan.FromSeconds(_settings.IntervalSeconds),
                stoppingToken);
        }
    }


    private TelemetryPayload BuildPayload()
    {
        var asset = _assets[_rng.Next(_assets.Length)];

        // Price: BTC around 67000, ETH/SOL scaled proportionally
        var basePrice = asset switch
        {
            "BTCUSDT" => 67_000m,
            "ETHUSDT" => 3_500m,
            _ => 180m
        };

        //jitter to simulate plausible market fluctuations
        var jitter = (decimal)(_rng.NextDouble() * 0.06 - 0.03);
        var price = Math.Round(basePrice * (1 + jitter), 2);

        // RSI between 10 and 90 (includes extreme zones to test Buy/Sell triggers)
        var rsiValue = Math.Round((decimal)(_rng.NextDouble() * 80 + 10), 1);

        return new TelemetryPayload(asset, price, rsiValue);
    }
}
