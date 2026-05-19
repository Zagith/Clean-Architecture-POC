using CQRS.MarketTelemetry.Domain.Interfaces;
using CQRS.MarketTelemetry.Infrastructure.Options;
using CQRS.MarketTelemetry.Infrastructure.Persistence;
using CQRS.MarketTelemetry.Infrastructure.Repositories;
using CQRS.MarketTelemetry.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CQRS.MarketTelemetry.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsql => npgsql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));


        services.AddScoped<ISnapshotRepository, SnapshotRepository>();

        services.Configure<TelegramOptions>(configuration.GetSection(TelegramOptions.SectionName));

        services.AddHttpClient(TelegramNotificationService.HttpClientName);

        services.AddScoped<ITelegramNotificationService, TelegramNotificationService>();

        return services;
    }
}
