namespace UtmMarket.Core.UseCases;

using UtmMarket.Core.Entities;
using System.Collections.Generic;
using System.Threading;

/// <summary>
/// Use case for retrieving all products in the system.
/// </summary>
public interface IGetAllProductsUseCase
{
    /// <summary>
    /// Executes the retrieval of all products using an asynchronous stream.
    /// </summary>
    IAsyncEnumerable<Product> ExecuteAsync(CancellationToken cancellationToken = default);
}
