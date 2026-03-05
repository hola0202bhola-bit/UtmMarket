namespace UtmMarket.Application;

using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Implementation of the use case for updating a client's active status.
/// </summary>
public class UpdateClientStatusUseCaseImpl(IClientRepository repository) : IUpdateClientStatusUseCase
{
    private readonly IClientRepository _repository = repository;

    public async Task<bool> ExecuteAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id), "A valid client ID is required.");

        // Verify the client exists
        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing == null) throw new KeyNotFoundException($"Client with ID {id} was not found.");

        return await _repository.UpdateStatusAsync(id, isActive, cancellationToken);
    }
}
