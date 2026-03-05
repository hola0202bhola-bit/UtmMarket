using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;
using System.Collections.Generic;

namespace UtmMarket.Application;

/// <summary>
/// Implementación del caso de uso para alertas de stock bajo.
/// </summary>
/// <param name="productRepository">El repositorio de productos.</param>
public class LowStockAlertUseCaseImpl(IProductRepository productRepository) : ILowStockAlertUseCase
{
    private readonly IProductRepository _productRepository = productRepository;

    /// <inheritdoc />
    public IAsyncEnumerable<Product> ExecuteAsync(int threshold)
    {
        var filter = new ProductFilter(MaxStock: threshold);
        return _productRepository.FindAsync(filter);
    }
}
