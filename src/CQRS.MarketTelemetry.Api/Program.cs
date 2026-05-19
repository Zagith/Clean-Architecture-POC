using CQRS.MarketTelemetry.Application.Behaviours;
using CQRS.MarketTelemetry.Application.Commands;
using CQRS.MarketTelemetry.Application.Options;
using CQRS.MarketTelemetry.Api.Middleware;
using CQRS.MarketTelemetry.Infrastructure;
using CQRS.MarketTelemetry.Infrastructure.Options;
using CQRS.MarketTelemetry.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Serilog;


Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext} - {Message:lj}{NewLine}{Exception}")
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting CQRS.MarketTelemetry.Api");

    var builder = WebApplication.CreateBuilder(args);


    builder.Host.UseSerilog((ctx, services, cfg) => cfg
        .ReadFrom.Configuration(ctx.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console(outputTemplate:
            "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext} - {Message:lj}{NewLine}{Exception}"));


    builder.Services.AddControllers();


    builder.Services.AddMediatR(cfg =>
        cfg.RegisterServicesFromAssembly(typeof(IngestMarketDataCommand).Assembly));


    builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));


    builder.Services.AddValidatorsFromAssembly(typeof(IngestMarketDataCommand).Assembly);


    builder.Services.Configure<TradingRulesOptions>(
        builder.Configuration.GetSection(TradingRulesOptions.SectionName));

    builder.Services.Configure<TelegramOptions>(
        builder.Configuration.GetSection(TelegramOptions.SectionName));


    builder.Services.AddInfrastructure(builder.Configuration);


    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();


    builder.Services.AddHealthChecks();

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }


    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync();
    }

    app.UseExceptionHandler();
    app.UseSerilogRequestLogging();
    app.MapControllers();
    app.MapHealthChecks("/health");

    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
