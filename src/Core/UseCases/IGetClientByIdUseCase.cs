namespace UtmMarket.Core.UseCases;

using UtmMarket.Core.Entities;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Use case for retrieving a client by its unique identifier.
/// </summary>
public interface IGetClientByIdUseCase
{
    /// <summary>
    /// Executes the retrieval of a client by its ID.
    /// </summary>
    /// <returns>The client if found; otherwise, null.</returns>
    Task<Client?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}
