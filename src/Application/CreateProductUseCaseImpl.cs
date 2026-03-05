namespace UtmMarket.Application;

using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;
using System.Threading;
using System.Threading.Tasks;

public class CreateProductUseCaseImpl(IProductRepository repository) : ICreateProductUseCase
{
    public Task<int> ExecuteAsync(Product product, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(product.Name)) throw new ArgumentException("Product name is required.");
        if (string.IsNullOrWhiteSpace(product.SKU)) throw new ArgumentException("Product SKU is required.");
        
        return repository.AddAsync(product, cancellationToken);
    }
}
