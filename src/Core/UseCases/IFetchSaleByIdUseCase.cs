namespace UtmMarket.Core.UseCases;

using UtmMarket.Core.Entities;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Use case for fetching a specific sale record by its unique identifier.
/// </summary>
public interface IFetchSaleByIdUseCase
{
    /// <summary>
    /// Executes the retrieval of a sale by its ID.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>The Sale aggregate if found; otherwise, null.</returns>
    Task<Sale?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}
