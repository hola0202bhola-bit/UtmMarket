namespace UtmMarket.Core.UseCases;

using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using System.Collections.Generic;
using System.Threading;

/// <summary>
/// Use case for searching products based on specific criteria.
/// </summary>
public interface ISearchProductsUseCase
{
    /// <summary>
    /// Executes the product search using the provided filter.
    /// </summary>
    IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken cancellationToken = default);
}
