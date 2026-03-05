namespace UtmMarket.Core.UseCases;

using UtmMarket.Core.Entities;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Use case for retrieving a specific product by its identifier.
/// </summary>
public interface IGetProductByIdUseCase
{
    /// <summary>
    /// Executes the retrieval of a product by ID.
    /// </summary>
    Task<Product?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}
