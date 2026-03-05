namespace UtmMarket.Core.UseCases;

using UtmMarket.Core.Entities;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Use case for updating the status property of an existing sale.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    /// <summary>
    /// Executes the update of a sale's status.
    /// </summary>
    /// <param name="saleId">The identifier of the sale.</param>
    /// <param name="status">The new status to apply.</param>
    /// <param name="cancellationToken">Token for operation cancellation.</param>
    /// <returns>True if the status update was successful; otherwise, false.</returns>
    Task<bool> ExecuteAsync(int saleId, SaleStatus status, CancellationToken cancellationToken = default);
}
