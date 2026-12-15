using DoomProtocol.Application.Abstractions.Caching;
using DoomProtocol.Application.Abstractions.Repositories;
using DoomProtocol.Application.Abstractions.Persistence;
using DoomProtocol.Infrastructure.Caching;
using DoomProtocol.Infrastructure.Persistence;
using DoomProtocol.Infrastructure.Repositories;
using Enyim.Caching;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DoomProtocol.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string is missing.");

        services.AddDbContext<DoomProtocolDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddEnyimMemcached(options =>
            options.AddServer("127.0.0.1", 11211));

        services.AddScoped<IChallengeCache, MemcachedChallengeCache>();

        services.AddScoped<IPlayerRepository, PlayerRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IChallengeRepository, ChallengeRepository>();

        return services;
    }
}
