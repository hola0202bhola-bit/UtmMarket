namespace UtmMarket.Core.Entities;

using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Representa una transacción de venta en el mercado.
/// </summary>
/// <param name="SaleID">Identificador único de la venta.</param>
/// <param name="Folio">Código único de folio para la transacción.</param>
public class Sale(int SaleID, string Folio)
{
    public int SaleID { get; } = SaleID;
    public string Folio
    {
        get => field;
        set => field = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Folio cannot be empty") : value;
    } = Folio;
    public DateTime SaleDate { get; init; } = DateTime.Now;
    public SaleStatus Status { get; set; } = SaleStatus.Pending;

    public List<SaleDetail> Details { get; set; } = [];

    /// <summary>
    /// Total de artículos en la venta.
    /// </summary>
    public int TotalItems => Details.Sum(d => d.Quantity);

    /// <summary>
    /// Monto total de la venta.
    /// </summary>
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);
}
