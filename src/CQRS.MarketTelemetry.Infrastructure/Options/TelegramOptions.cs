namespace CQRS.MarketTelemetry.Infrastructure.Options;

public sealed class TelegramOptions
{
    public const string SectionName = "TelegramSettings";

    public string BotToken { get; init; } = string.Empty;
    public string ChatId { get; init; } = string.Empty;
}
