namespace UtmMarket.Application;

using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Implementation of the use case for creating a new client.
/// </summary>
public class CreateClientUseCaseImpl(IClientRepository repository) : ICreateClientUseCase
{
    private readonly IClientRepository _repository = repository;

    public async Task<int> ExecuteAsync(Client client, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(client.NombreCompleto)) throw new ArgumentException("Full name is required.");
        if (string.IsNullOrWhiteSpace(client.Email)) throw new ArgumentException("Email is required.");
        
        // Check if a client with the same email already exists
        var existingClient = await _repository.GetByEmailAsync(client.Email, cancellationToken);
        if (existingClient != null) throw new InvalidOperationException($"A client with the email '{client.Email}' already exists.");

        return await _repository.AddAsync(client, cancellationToken);
    }
}
