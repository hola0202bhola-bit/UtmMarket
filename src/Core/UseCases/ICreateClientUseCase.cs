namespace UtmMarket.Core.UseCases;

using UtmMarket.Core.Entities;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Use case for creating a new client.
/// </summary>
public interface ICreateClientUseCase
{
    /// <summary>
    /// Executes the creation of a new client.
    /// </summary>
    /// <returns>The ID of the newly created client.</returns>
    Task<int> ExecuteAsync(Client client, CancellationToken cancellationToken = default);
}
