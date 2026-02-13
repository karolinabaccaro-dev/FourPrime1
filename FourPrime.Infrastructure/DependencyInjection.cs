using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FourPrime.Infrastructure.Persistence;
using FourPrime.Infrastructure.Persistence.Seed;
using FourPrime.Application.Abstractions.Repositories;
using FourPrime.Application.Services;
using FourPrime.Infrastructure.Services;
using FourPrime.Infrastructure.Repositories2;

namespace FourPrime.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // DbContext (SEM Identity)
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped<ICarroRepository, EfCarroRepository>();
        services.AddScoped<IMarcaRepository, EfMarcaRepository>();
        services.AddScoped<ICategoriaRepository, EfCategoriaRepository>();

        // Services
        services.AddScoped<ICarroQueryService, CarroQueryService>();
        services.AddScoped<ICatalogLookupService, CatalogLookupService>();

        // DataBaseSeeder
        services.AddScoped<DataBaseSeeder>();

        return services;
    }
}