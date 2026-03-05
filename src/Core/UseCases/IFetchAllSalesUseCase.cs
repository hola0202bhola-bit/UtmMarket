namespace UtmMarket.Core.UseCases;

using UtmMarket.Core.Entities;
using System.Collections.Generic;
using System.Threading;

/// <summary>
/// Use case for fetching all sales records from the system.
/// Optimized for performance using asynchronous streams.
/// </summary>
public interface IFetchAllSalesUseCase
{
    /// <summary>
    /// Executes the retrieval of all sales.
    /// </summary>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>An asynchronous stream of Sale domain objects.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken cancellationToken = default);
}
