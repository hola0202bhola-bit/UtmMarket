namespace UtmMarket.Core.Entities;

/// <summary>
/// Representa el estatus de una venta.
/// </summary>
public enum SaleStatus : byte
{
    Pending = 1,
    Completed = 2,
    Cancelled = 3
}
