namespace UtmMarket.Application;

using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;
using System.Collections.Generic;
using System.Threading;

/// <summary>
/// Implementation of the use case for searching clients based on criteria.
/// </summary>
public class SearchClientsUseCaseImpl(IClientRepository repository) : ISearchClientsUseCase
{
    private readonly IClientRepository _repository = repository;

    public IAsyncEnumerable<Client> ExecuteAsync(ClientFilter filter, CancellationToken cancellationToken = default)
    {
        return _repository.FindAsync(filter, cancellationToken);
    }
}
