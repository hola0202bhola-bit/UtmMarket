namespace UtmMarket.Application;

using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;
using System.Threading;
using System.Threading.Tasks;

public class FetchSaleByIdUseCaseImpl(ISaleRepository repository) : IFetchSaleByIdUseCase
{
    public Task<Sale?> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0) return Task.FromResult<Sale?>(null);
        return repository.GetByIdAsync(id, cancellationToken);
    }
}
