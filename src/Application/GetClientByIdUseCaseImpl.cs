namespace UtmMarket.Application;

using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Implementation of the use case for fetching a client by its ID.
/// </summary>
public class GetClientByIdUseCaseImpl(IClientRepository repository) : IGetClientByIdUseCase
{
    private readonly IClientRepository _repository = repository;

    public Task<Client?> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id), "The client ID must be greater than zero.");
        
        return _repository.GetByIdAsync(id, cancellationToken);
    }
}
