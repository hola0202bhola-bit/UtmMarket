namespace UtmMarket.Infrastructure.Models.Data;

/// <summary>
/// Representa la entidad de base de datos para la tabla 'Venta'.
/// Optimizado para Native AOT y mapeo manual sin reflexión.
/// </summary>
/// <param name="VentaID">Identificador único de la venta.</param>
/// <param name="Folio">Código único de folio de la venta.</param>
public partial class VentaEntity(int VentaID, string Folio)
{
    public int VentaID { get; init; } = VentaID;
    public string Folio { get; init; } = Folio;

    public DateTime FechaVenta { get; set; }
    public int TotalArticulos { get; set; }
    public decimal TotalVenta { get; set; }

    public byte Estatus
    {
        get => field;
        set => field = (value is < 1 or > 3) ? throw new ArgumentOutOfRangeException(nameof(Estatus), "Estatus inválido (1: Pendiente, 2: Completada, 3: Cancelada).") : value;
    }
}
