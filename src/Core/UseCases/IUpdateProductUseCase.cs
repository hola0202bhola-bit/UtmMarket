namespace UtmMarket.Core.UseCases;

using UtmMarket.Core.Entities;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Use case for updating an existing product's information.
/// </summary>
public interface IUpdateProductUseCase
{
    /// <summary>
    /// Executes the update of a product.
    /// </summary>
    /// <returns>True if the update was successful.</returns>
    Task<bool> ExecuteAsync(Product product, CancellationToken cancellationToken = default);
}
