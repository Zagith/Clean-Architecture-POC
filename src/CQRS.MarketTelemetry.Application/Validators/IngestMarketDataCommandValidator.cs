using FluentValidation;
using CQRS.MarketTelemetry.Application.Commands;

namespace CQRS.MarketTelemetry.Application.Validators;

public sealed class IngestMarketDataCommandValidator : AbstractValidator<IngestMarketDataCommand>
{
    private const decimal MinimumPrice = 0.0001m;
    private const decimal MinimumRsiValue = 0m;
    private const decimal MaximumRsiValue = 100m;

    public IngestMarketDataCommandValidator()
    {
        RuleFor(x => x.AssetSymbol)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.Price)
            .GreaterThan(MinimumPrice)
            .WithMessage($"Price must be greater than {MinimumPrice}.");

        RuleFor(x => x.RsiValue)
            .InclusiveBetween(MinimumRsiValue, MaximumRsiValue)
            .WithMessage($"RSI must be between {MinimumRsiValue} and {MaximumRsiValue}.");
    }
}
