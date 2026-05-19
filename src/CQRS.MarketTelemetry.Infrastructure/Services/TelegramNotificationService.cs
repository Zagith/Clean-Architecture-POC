using System.Net.Http.Json;
using CQRS.MarketTelemetry.Domain.Entities;
using CQRS.MarketTelemetry.Domain.Interfaces;
using CQRS.MarketTelemetry.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace CQRS.MarketTelemetry.Infrastructure.Services;

internal sealed class TelegramNotificationService : ITelegramNotificationService
{
    // Named client key — avoids magic strings in DI registration
    public const string HttpClientName = "TelegramBot";

    private static readonly string TelegramApiBase = "https://api.telegram.org";

    private readonly HttpClient _httpClient;
    private readonly TelegramOptions _options;

    public TelegramNotificationService(IHttpClientFactory httpClientFactory, IOptions<TelegramOptions> options)
    {
        _httpClient = httpClientFactory.CreateClient(HttpClientName);
        _options = options.Value;
    }

    public async Task SendAlertAsync(MarketSnapshot snapshot, CancellationToken cancellationToken = default)
    {
        var message = FormatAlertMessage(snapshot);
        var url = BuildSendMessageUrl();

        var payload = new { chat_id = _options.ChatId, text = message, parse_mode = "Markdown" };

        var response = await _httpClient.PostAsJsonAsync(url, payload, cancellationToken);

        // Non-critical path: log-and-swallow is acceptable here for a PoC.
        // In production, consider publishing a domain event and retrying via a background job.
        response.EnsureSuccessStatusCode();
    }

    private string BuildSendMessageUrl()
        => $"{TelegramApiBase}/bot{_options.BotToken}/sendMessage";

    private static string FormatAlertMessage(MarketSnapshot snapshot)
        => $"*Market Alert*\n" +
           $"Asset: `{snapshot.AssetSymbol}`\n" +
           $"Action: *{snapshot.CalculatedAction}*\n" +
           $"Price: `{snapshot.Price:F8}`\n" +
           $"RSI: `{snapshot.RsiValue:F2}`\n" +
           $"Time: `{snapshot.Timestamp:u}`";
}
