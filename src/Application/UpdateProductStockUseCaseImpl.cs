namespace UtmMarket.Application;

using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;
using System.Threading;
using System.Threading.Tasks;

public class UpdateProductStockUseCaseImpl(IProductRepository repository) : IUpdateProductStockUseCase
{
    public async Task<bool> ExecuteAsync(int productId, int newStock, CancellationToken cancellationToken = default)
    {
        if (productId <= 0) return false;
        if (newStock < 0) throw new ArgumentException("Stock cannot be negative.");

        return await repository.UpdateStockAsync(productId, newStock, cancellationToken);
    }
}
