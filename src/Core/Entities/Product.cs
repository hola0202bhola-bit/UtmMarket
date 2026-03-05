namespace UtmMarket.Core.Entities;

/// <summary>
/// Representa un producto en el catálogo del sistema.
/// </summary>
/// <param name="ProductID">Identificador único del producto.</param>
/// <param name="Name">Nombre descriptivo del producto.</param>
/// <param name="SKU">Stock Keeping Unit (Código de referencia único).</param>
public class Product(int ProductID, string Name, string SKU)
{
    public int ProductID { get; } = ProductID;
    public string Name { get; set; } = Name;
    public string SKU { get; set; } = SKU;
    public string? Brand { get; set; }

    public decimal Price
    {
        get => field;
        set
        {
            if (value < 0) throw new ArgumentException("El precio no puede ser negativo.");
            field = value;
        }
    } = 0;

    public int Stock
    {
        get => field;
        set
        {
            if (value < 0) throw new ArgumentException("El stock no puede ser negativo.");
            field = value;
        }
    } = 0;
}
