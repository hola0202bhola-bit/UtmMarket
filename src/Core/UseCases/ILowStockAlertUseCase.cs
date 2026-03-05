using UtmMarket.Core.Entities;
using System.Collections.Generic;

namespace UtmMarket.Core.UseCases;

/// <summary>
/// Define el caso de uso para identificar productos con stock bajo.
/// </summary>
public interface ILowStockAlertUseCase
{
    /// <summary>
    /// Recupera productos cuyo stock es menor o igual al umbral especificado.
    /// </summary>
    /// <param name="threshold">El umbral de stock bajo.</param>
    /// <returns>Un flujo asíncrono de productos con stock bajo.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(int threshold);
}
