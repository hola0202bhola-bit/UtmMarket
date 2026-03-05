namespace UtmMarket.Core.UseCases;

using UtmMarket.Core.Entities;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Use case for creating a new product.
/// </summary>
public interface ICreateProductUseCase
{
    /// <summary>
    /// Executes the creation of a new product.
    /// </summary>
    /// <returns>The ID of the newly created product.</returns>
    Task<int> ExecuteAsync(Product product, CancellationToken cancellationToken = default);
}
