using Kawa.Domain.Interfaces;
using Kawa.Infrastructure.Data;
using Kawa.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kawa.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<KawaDbContext>(opts =>
            opts.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(KawaDbContext).Assembly.FullName)
            )
        );

        services.AddScoped<IClientRepository, ClientRepository>();

        return services;
    }
}
