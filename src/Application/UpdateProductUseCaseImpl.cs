namespace UtmMarket.Application;

using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;
using System.Threading;
using System.Threading.Tasks;

public class UpdateProductUseCaseImpl(IProductRepository repository) : IUpdateProductUseCase
{
    public async Task<bool> ExecuteAsync(Product product, CancellationToken cancellationToken = default)
    {
        if (product.ProductID <= 0) return false;
        
        var existing = await repository.GetByIdAsync(product.ProductID, cancellationToken);
        if (existing == null) return false;

        return await repository.UpdateAsync(product, cancellationToken);
    }
}
