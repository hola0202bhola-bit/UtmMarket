namespace UtmMarket.Core.Repositories;

using UtmMarket.Core.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Criterios de filtrado para la búsqueda de productos.
/// Utiliza un registro (record) para inmutabilidad y compatibilidad con AOT.
/// </summary>
/// <param name="Name">Filtro por nombre (búsqueda parcial).</param>
/// <param name="SKU">Filtro por código SKU exacto.</param>
/// <param name="MinPrice">Precio mínimo.</param>
/// <param name="MaxPrice">Precio máximo.</param>
public record ProductFilter(
    string? Name = null,
    string? SKU = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int? MaxStock = null);

/// <summary>
/// Define el contrato de persistencia para la entidad Product.
/// Sigue los principios de Clean Architecture operando exclusivamente con objetos de dominio.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Recupera todos los productos mediante streaming asíncrono.
    /// Optimiza el uso de memoria al no cargar la lista completa en RAM.
    /// </summary>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>Un flujo asíncrono de productos.</returns>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca un producto por su identificador único.
    /// </summary>
    /// <param name="id">ID del producto en la base de datos.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>El producto si existe; de lo contrario, null.</returns>
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca productos que coincidan con los criterios especificados.
    /// </summary>
    /// <param name="filter">Objeto con los parámetros de búsqueda.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>Un flujo asíncrono de productos que coinciden con el filtro.</returns>
    IAsyncEnumerable<Product> FindAsync(ProductFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Registra un nuevo producto en el sistema.
    /// </summary>
    /// <param name="product">Objeto de dominio a persistir.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>El ID generado para el nuevo producto.</returns>
    Task<int> AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza la información de un producto existente.
    /// </summary>
    /// <param name="product">Objeto de dominio con los cambios.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>True si la actualización fue exitosa.</returns>
    Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Realiza una actualización atómica del stock de un producto.
    /// </summary>
    /// <param name="id">ID del producto.</param>
    /// <param name="newStock">Nueva cantidad en inventario.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>True si el stock fue actualizado.</returns>
    Task<bool> UpdateStockAsync(int id, int newStock, CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina un producto del sistema.
    /// </summary>
    /// <param name="id">ID del producto a eliminar.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>True si el producto fue eliminado.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
