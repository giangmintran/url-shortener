using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using UrlShortener.Application.Interfaces;
using UrlShortener.Infrastructure.Cache;
using UrlShortener.Infrastructure.Generators;
using UrlShortener.Infrastructure.Persistence;
using UrlShortener.Infrastructure.Persistence.Repositories;

namespace UrlShortener.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("SqlServer");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("ConnectionStrings:SqlServer is required.");
            }

            services.AddDbContextPool<AppDbContext>(options =>
                options.UseSqlServer(connectionString, sql =>
                {
                    sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                    sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(5), null);
                }));

            var redisConnection = configuration.GetConnectionString("Redis");

            if (!string.IsNullOrWhiteSpace(redisConnection))
            {
                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = redisConnection;
                    options.InstanceName = "url-shortener:";
                });
            }
            else
            {
                services.AddDistributedMemoryCache();
            }

            services.AddScoped<IUrlRepository, UrlRepository>();
            services.AddScoped<ICacheService, RedisCacheService>();
            services.TryAddSingleton<IShortCodeGenerator, Base62Generator>();

            services.AddHealthChecks()
                .AddDbContextCheck<AppDbContext>("sqlserver");

            return services;
        }

        public static async Task ApplyDatabaseMigrationsAsync(this IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hasMigrations = dbContext.Database.GetMigrations().Any();

            if (hasMigrations)
            {
                await dbContext.Database.MigrateAsync(cancellationToken);
            }
            else
            {
                await dbContext.Database.EnsureCreatedAsync(cancellationToken);
            }
        }

    }
}
