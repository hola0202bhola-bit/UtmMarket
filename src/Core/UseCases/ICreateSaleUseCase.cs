namespace UtmMarket.Core.UseCases;

using UtmMarket.Core.Entities;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Use case for orchestrating the creation and persistence of a new sale.
/// </summary>
public interface ICreateSaleUseCase
{
    /// <summary>
    /// Executes the creation of a new sale.
    /// </summary>
    /// <param name="sale">The sale aggregate to create.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>The persisted sale aggregate with its database-assigned identity.</returns>
    Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default);
}
