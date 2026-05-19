using CQRS.MarketTelemetry.Simulator;
using CQRS.MarketTelemetry.Simulator.Options;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext} - {Message:lj}{NewLine}{Exception}")
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting CQRS.MarketTelemetry.Simulator");

    var host = Host.CreateDefaultBuilder(args)
        .UseSerilog((ctx, services, cfg) => cfg
            .ReadFrom.Configuration(ctx.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .WriteTo.Console(outputTemplate:
                "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext} - {Message:lj}{NewLine}{Exception}"))
        .ConfigureServices((context, services) =>
        {

            services.Configure<SimulatorSettings>(
                context.Configuration.GetSection(SimulatorSettings.SectionName));


            services.AddHttpClient("TelemetryApi", (sp, client) =>
            {
                var settings = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<SimulatorSettings>>().Value;
                if (!string.IsNullOrEmpty(settings.ApiBaseUrl))
                {
                    client.BaseAddress = new Uri(settings.ApiBaseUrl.TrimEnd('/') + "/");
                }
                client.Timeout = TimeSpan.FromSeconds(10);
            });


            services.AddHostedService<SimulatorWorker>();
        })
        .Build();

    await host.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Simulator host terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
