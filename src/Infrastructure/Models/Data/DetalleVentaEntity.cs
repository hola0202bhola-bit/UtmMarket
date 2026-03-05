namespace UtmMarket.Infrastructure.Models.Data;

/// <summary>
/// Representa la entidad de base de datos para la tabla 'DetalleVenta'.
/// Optimizado para Native AOT y mapeo manual sin reflexión.
/// </summary>
/// <param name="DetalleID">Identificador único del detalle.</param>
/// <param name="VentaID">Identificador de la venta asociada.</param>
/// <param name="ProductoID">Identificador del producto asociado.</param>
public partial class DetalleVentaEntity(int DetalleID, int VentaID, int ProductoID)
{
    public int DetalleID { get; init; } = DetalleID;
    public int VentaID { get; init; } = VentaID;
    public int ProductoID { get; init; } = ProductoID;

    public decimal PrecioUnitario
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentOutOfRangeException(nameof(PrecioUnitario), "El precio unitario no puede ser negativo.") : value;
    }

    public int Cantidad
    {
        get => field;
        set => field = value <= 0 ? throw new ArgumentOutOfRangeException(nameof(Cantidad), "La cantidad debe ser mayor a cero.") : value;
    }

    public decimal TotalDetalle { get; set; }
}
