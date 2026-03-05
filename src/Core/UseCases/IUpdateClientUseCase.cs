namespace UtmMarket.Core.UseCases;

using UtmMarket.Core.Entities;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Use case for updating an existing client.
/// </summary>
public interface IUpdateClientUseCase
{
    /// <summary>
    /// Executes the update of a client's information.
    /// </summary>
    /// <returns>True if the update was successful; otherwise, false.</returns>
    Task<bool> ExecuteAsync(Client client, CancellationToken cancellationToken = default);
}
