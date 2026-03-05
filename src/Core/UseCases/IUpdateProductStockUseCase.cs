namespace UtmMarket.Core.UseCases;

using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Use case for updating only the stock of a product (Atomic Update).
/// </summary>
public interface IUpdateProductStockUseCase
{
    /// <summary>
    /// Executes the stock update for a product.
    /// </summary>
    Task<bool> ExecuteAsync(int productId, int newStock, CancellationToken cancellationToken = default);
}
