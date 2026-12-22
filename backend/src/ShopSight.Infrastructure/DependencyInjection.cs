using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopSight.Application.HealthChecks;
using ShopSight.Domain.HealthChecks;
using ShopSight.Domain.Shops;
using ShopSight.Infrastructure.Data;
using ShopSight.Infrastructure.HealthChecks;
using ShopSight.Infrastructure.Shops;

namespace ShopSight.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "Default";

    private const string SerpApiClientName = "SerpApi";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString(ConnectionStringName)));

        services.AddScoped<IShopRepository, ShopRepository>();
        services.AddScoped<IHealthCheckRepository, HealthCheckRepository>();
        AddAnswerProvider(services, configuration);

        services.AddHealthChecks()
            .AddDbContextCheck<AppDbContext>();

        return services;
    }

    public static async Task MigrateDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await dbContext.Database.MigrateAsync();
    }

    private static void AddAnswerProvider(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(new DemoShops([DemoData.ShopId]));
        services.AddSingleton<FakeAnswerProvider>();
        services.AddSingleton<IDemoAnswerProvider>(provider => provider.GetRequiredService<FakeAnswerProvider>());

        var apiKey = configuration["SerpApi:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            services.AddSingleton<IAnswerProvider>(provider => provider.GetRequiredService<FakeAnswerProvider>());
            return;
        }

        services.AddHttpClient(SerpApiClientName, client => client.Timeout = TimeSpan.FromSeconds(90)).RemoveAllLoggers();
        services.AddTransient<IAnswerProvider>(provider =>
            new SerpApiAnswerProvider(provider.GetRequiredService<IHttpClientFactory>().CreateClient(SerpApiClientName), apiKey));
    }
}
