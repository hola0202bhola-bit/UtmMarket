namespace UtmMarket.Application.DependencyInjection;

using Microsoft.Extensions.DependencyInjection;
using UtmMarket.Core.UseCases;
using UtmMarket.Application;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Product Use Cases
        services.AddScoped<IGetAllProductsUseCase, GetAllProductsUseCaseImpl>();
        services.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCaseImpl>();
        services.AddScoped<ISearchProductsUseCase, SearchProductsUseCaseImpl>();
        services.AddScoped<ICreateProductUseCase, CreateProductUseCaseImpl>();
        services.AddScoped<IUpdateProductUseCase, UpdateProductUseCaseImpl>();
        services.AddScoped<IUpdateProductStockUseCase, UpdateProductStockUseCaseImpl>();
        services.AddScoped<ILowStockAlertUseCase, LowStockAlertUseCaseImpl>();

        // Sales Use Cases
        services.AddScoped<IFetchAllSalesUseCase, FetchAllSalesUseCaseImpl>();
        services.AddScoped<IFetchSaleByIdUseCase, FetchSaleByIdUseCaseImpl>();
        services.AddScoped<IFetchSalesByFilterUseCase, FetchSalesByFilterUseCaseImpl>();
        services.AddScoped<ICreateSaleUseCase, CreateSaleUseCaseImpl>();
        services.AddScoped<IUpdateSaleStatusUseCase, UpdateSaleStatusUseCaseImpl>();

        // Client Use Cases
        services.AddScoped<IGetAllClientsUseCase, GetAllClientsUseCaseImpl>();
        services.AddScoped<IGetClientByIdUseCase, GetClientByIdUseCaseImpl>();
        services.AddScoped<ISearchClientsUseCase, SearchClientsUseCaseImpl>();
        services.AddScoped<ICreateClientUseCase, CreateClientUseCaseImpl>();
        services.AddScoped<IUpdateClientUseCase, UpdateClientUseCaseImpl>();
        services.AddScoped<IUpdateClientStatusUseCase, UpdateClientStatusUseCaseImpl>();

        return services;
    }
}
