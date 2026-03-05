namespace UtmMarket.Core.UseCases;

using UtmMarket.Core.Entities;
using System.Collections.Generic;
using System.Threading;

/// <summary>
/// Use case for retrieving all clients in the system.
/// </summary>
public interface IGetAllClientsUseCase
{
    /// <summary>
    /// Executes the retrieval of all clients using an asynchronous stream.
    /// </summary>
    IAsyncEnumerable<Client> ExecuteAsync(CancellationToken cancellationToken = default);
}
