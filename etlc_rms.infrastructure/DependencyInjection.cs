using etlc_rms.infrastructure.Data;
using etlc_rms.infrastructure.Data.Interceptors;
using etlc_rms.infrastructure.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace etlc_rms.infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

        services.AddScoped<SyncContext>();
        services.AddScoped<SyncOutboxInterceptor>();

        services.AddDbContext<RmsDbContext>((sp, options) =>
        {
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsAssembly(typeof(RmsDbContext).Assembly.FullName);
            });
            options.AddInterceptors(sp.GetRequiredService<SyncOutboxInterceptor>());
        });

        services.AddScoped<RmsDbSeeder>();

        return services;
    }
}
