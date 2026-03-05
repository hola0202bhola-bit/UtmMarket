namespace UtmMarket.Application;

using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;
using System.Threading;
using System.Threading.Tasks;

public class GetProductByIdUseCaseImpl(IProductRepository repository) : IGetProductByIdUseCase
{
    public Task<Product?> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0) return Task.FromResult<Product?>(null);
        return repository.GetByIdAsync(id, cancellationToken);
    }
}
