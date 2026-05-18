using DotnetTemplate.Application.Common.Interfaces;
using DotnetTemplate.Application.Interfaces;
using DotnetTemplate.Domain.Interfaces;
using DotnetTemplate.Infrastructure.Data;
using DotnetTemplate.Infrastructure.Repositories;
using DotnetTemplate.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace DotnetTemplate.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        // Register Repositories
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Register Redis (optional - will gracefully handle connection failures)
        var redisConfiguration = configuration["Redis:Configuration"] ?? "localhost:6379";
        services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            try
            {
                var options = ConfigurationOptions.Parse(redisConfiguration);
                options.AbortOnConnectFail = false; // Don't fail immediately, allow retries
                options.ConnectTimeout = 5000; // 5 second timeout
                options.SyncTimeout = 5000;
                return ConnectionMultiplexer.Connect(options);
            }
            catch (Exception ex)
            {
                // Log the error but don't crash the application
                Console.WriteLine($"Warning: Could not connect to Redis: {ex.Message}");
                Console.WriteLine("Application will continue without caching.");
                // Return a null connection - the cache service should handle this
                return null!;
            }
        });

        // Register Cache Service
        services.AddSingleton<ICacheService, RedisCacheService>();

        // Register Current User Service (for audit trail)
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }
}

// Made with Bob
