namespace UtmMarket.Application;

using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Implementation of the use case for updating an existing client.
/// </summary>
public class UpdateClientUseCaseImpl(IClientRepository repository) : IUpdateClientUseCase
{
    private readonly IClientRepository _repository = repository;

    public async Task<bool> ExecuteAsync(Client client, CancellationToken cancellationToken = default)
    {
        if (client.ClientID <= 0) throw new ArgumentException("A valid client ID is required for updates.");
        if (string.IsNullOrWhiteSpace(client.NombreCompleto)) throw new ArgumentException("Full name is required.");
        if (string.IsNullOrWhiteSpace(client.Email)) throw new ArgumentException("Email is required.");

        // Verify the client exists
        var existing = await _repository.GetByIdAsync(client.ClientID, cancellationToken);
        if (existing == null) throw new KeyNotFoundException($"Client with ID {client.ClientID} was not found.");

        return await _repository.UpdateAsync(client, cancellationToken);
    }
}
