namespace UtmMarket.Application;

using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;
using System.Collections.Generic;
using System.Threading;

/// <summary>
/// Implementation of the use case for fetching all clients.
/// </summary>
public class GetAllClientsUseCaseImpl(IClientRepository repository) : IGetAllClientsUseCase
{
    private readonly IClientRepository _repository = repository;

    public IAsyncEnumerable<Client> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
