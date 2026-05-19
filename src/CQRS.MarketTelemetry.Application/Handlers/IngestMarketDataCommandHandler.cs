using CQRS.MarketTelemetry.Application.Commands;
using CQRS.MarketTelemetry.Application.Options;
using CQRS.MarketTelemetry.Domain.Entities;
using CQRS.MarketTelemetry.Domain.Enums;
using CQRS.MarketTelemetry.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Options;

namespace CQRS.MarketTelemetry.Application.Handlers;

public sealed class IngestMarketDataCommandHandler : IRequestHandler<IngestMarketDataCommand>
{
    private readonly ISnapshotRepository _repository;
    private readonly ITelegramNotificationService _telegramService;
    private readonly TradingRulesOptions _tradingRules;

    public IngestMarketDataCommandHandler(
        ISnapshotRepository repository,
        ITelegramNotificationService telegramService,
        IOptions<TradingRulesOptions> tradingRulesOptions)
    {
        _repository = repository;
        _telegramService = telegramService;
        _tradingRules = tradingRulesOptions.Value;
    }

    public async Task Handle(IngestMarketDataCommand request, CancellationToken cancellationToken)
    {
        var snapshot = MarketSnapshot.Create(request.AssetSymbol, request.Price, request.RsiValue);

        snapshot.EvaluateMarketCondition(
            _tradingRules.RsiBuyThreshold,
            _tradingRules.RsiSellThreshold);

        await _repository.AddAsync(snapshot, cancellationToken);

        if (snapshot.CalculatedAction != MarketAction.Hold)
        {
            await _telegramService.SendAlertAsync(snapshot, cancellationToken);
        }
    }
}
