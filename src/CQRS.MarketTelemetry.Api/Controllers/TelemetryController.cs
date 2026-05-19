using CQRS.MarketTelemetry.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRS.MarketTelemetry.Api.Controllers;

[ApiController]
[Route("api/webhooks")]
public sealed class TelemetryController : ControllerBase
{
    private readonly ISender _mediator;

    public TelemetryController(ISender mediator)
        => _mediator = mediator;

    /// <summary>
    /// Receives raw market telemetry from a TradingView webhook.
    /// Validation is handled by the MediatR pipeline (FluentValidation behaviour).
    /// A 422 with RFC 7807 body is returned automatically on invalid input.
    /// </summary>
    [HttpPost("telemetry")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> IngestTelemetry(
        [FromBody] IngestMarketDataCommand command,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);
        return Accepted();
    }
}
