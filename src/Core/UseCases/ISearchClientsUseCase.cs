namespace UtmMarket.Core.UseCases;

using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using System.Collections.Generic;
using System.Threading;

/// <summary>
/// Use case for searching clients based on specific criteria.
/// </summary>
public interface ISearchClientsUseCase
{
    /// <summary>
    /// Executes the client search using the provided filter.
    /// </summary>
    IAsyncEnumerable<Client> ExecuteAsync(ClientFilter filter, CancellationToken cancellationToken = default);
}
