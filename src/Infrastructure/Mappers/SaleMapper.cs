namespace UtmMarket.Infrastructure.Mappers;

using UtmMarket.Core.Entities;
using UtmMarket.Infrastructure.Models.Data;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Mapeador de alto rendimiento para ventas y sus detalles.
/// Implementado con métodos de extensión para garantizar compatibilidad con Native AOT.
/// </summary>
public static class SaleMapper
{
    #region Sale Mapping

    /// <summary>
    /// Convierte un objeto de dominio <see cref="Sale"/> en su representación de persistencia <see cref="VentaEntity"/>.
    /// </summary>
    public static VentaEntity ToEntity(this Sale sale) => new(sale.SaleID, sale.Folio)
    {
        FechaVenta = sale.SaleDate,
        TotalArticulos = sale.TotalItems,
        TotalVenta = sale.TotalSale,
        Estatus = (byte)sale.Status
    };

    /// <summary>
    /// Convierte una entidad de base de datos <see cref="VentaEntity"/> en un objeto de dominio <see cref="Sale"/>.
    /// </summary>
    /// <param name="entity">Entidad de venta.</param>
    /// <param name="details">Lista de detalles asociados (opcional).</param>
    /// <returns>Objeto de dominio Sale.</returns>
    public static Sale ToDomain(this VentaEntity entity, IEnumerable<SaleDetail>? details = null)
    {
        var sale = new Sale(entity.VentaID, entity.Folio)
        {
            SaleDate = entity.FechaVenta,
            Status = (SaleStatus)entity.Estatus
        };

        if (details != null)
        {
            foreach (var detail in details)
            {
                sale.Details.Add(detail);
            }
        }

        return sale;
    }

    #endregion

    #region SaleDetail Mapping

    /// <summary>
    /// Convierte un objeto de dominio <see cref="SaleDetail"/> en su representación de persistencia <see cref="DetalleVentaEntity"/>.
    /// </summary>
    public static DetalleVentaEntity ToEntity(this SaleDetail detail, int ventaId, int detalleId = 0) => new(detalleId, ventaId, detail.Product.ProductID)
    {
        PrecioUnitario = detail.UnitPrice,
        Cantidad = detail.Quantity,
        TotalDetalle = detail.TotalDetail
    };

    /// <summary>
    /// Convierte una entidad de base de datos <see cref="DetalleVentaEntity"/> en un objeto de dominio <see cref="SaleDetail"/>.
    /// Requiere la instancia del Producto ya cargada para mantener la integridad del dominio.
    /// </summary>
    public static SaleDetail ToDomain(this DetalleVentaEntity entity, Product product)
    {
        return new SaleDetail(product, entity.Cantidad)
        {
            UnitPrice = entity.PrecioUnitario
        };
    }

    #endregion
}
