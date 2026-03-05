namespace UtmMarket.Core.Entities;

/// <summary>
/// Representa el detalle individual de una venta.
/// </summary>
/// <param name="Product">Producto asociado al detalle.</param>
/// <param name="Quantity">Cantidad de unidades vendidas.</param>
public class SaleDetail(Product Product, int Quantity)
{
    public int DetalleID { get; set; }
    public int ProductID { get; } = Product.ProductID;
    public Product Product { get; } = Product;
    public decimal UnitPrice { get; init; } = Product.Price;
    
    public int Quantity
    {
        get => field;
        set
        {
            if (value <= 0) throw new ArgumentException("La cantidad debe ser mayor a cero.");
            field = value;
        }
    } = Quantity;

    public decimal TotalDetail => UnitPrice * Quantity;
}
