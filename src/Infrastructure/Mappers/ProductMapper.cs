namespace UtmMarket.Infrastructure.Mappers;

using UtmMarket.Core.Entities;
using UtmMarket.Infrastructure.Models.Data;

/// <summary>
/// Mapeador de alto rendimiento para productos utilizando métodos de extensión.
/// Diseñado para ser 100% compatible con Native AOT al evitar la reflexión.
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Convierte un objeto de dominio <see cref="Product"/> en su representación de persistencia <see cref="ProductoEntity"/>.
    /// </summary>
    /// <param name="product">El objeto de dominio.</param>
    /// <returns>Una nueva instancia de <see cref="ProductoEntity"/>.</returns>
    public static ProductoEntity ToEntity(this Product product) => new(product.ProductID, product.SKU)
    {
        Nombre = product.Name,
        Marca = product.Brand,
        Precio = product.Price,
        Stock = product.Stock
    };

    /// <summary>
    /// Convierte una entidad de persistencia <see cref="ProductoEntity"/> en un objeto de dominio <see cref="Product"/>.
    /// </summary>
    /// <param name="entity">La entidad de base de datos.</param>
    /// <returns>Una nueva instancia de <see cref="Product"/>.</returns>
    public static Product ToDomain(this ProductoEntity entity) => new(entity.ProductoID, entity.Nombre, entity.SKU)
    {
        Brand = entity.Marca ?? string.Empty,
        Price = entity.Precio,
        Stock = entity.Stock
    };
}
