namespace UtmMarket.Core.UseCases;

using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using System.Collections.Generic;
using System.Threading;

/// <summary>
/// Use case for fetching sales records based on specific domain criteria.
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    /// <summary>
    /// Executes the search for sales matching the provided filter.
    /// </summary>
    /// <param name="filter">Object containing filtering parameters.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>An asynchronous stream of matching Sale domain objects.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken = default);
}
