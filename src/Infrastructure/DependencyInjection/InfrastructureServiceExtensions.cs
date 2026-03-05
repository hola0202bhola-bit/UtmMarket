namespace UtmMarket.Infrastructure.DependencyInjection;

using Microsoft.Extensions.DependencyInjection;
using UtmMarket.Core.Repositories;
using UtmMarket.Infrastructure.Persistence;
using UtmMarket.Infrastructure.Repositories;

/// <summary>
/// Extensiones para el registro de servicios de infraestructura.
/// </summary>
public static class InfrastructureServiceExtensions
{
    /// <summary>
    /// Registra los servicios de persistencia y base de datos.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
        
        // Repositorios
        services.AddScoped<IProductRepository, ProductRepositoryImpl>();
        services.AddScoped<ISaleRepository, SaleRepositoryImpl>();
        services.AddScoped<IClientRepository, ClientRepositoryImpl>();
        
        return services;
    }
}
