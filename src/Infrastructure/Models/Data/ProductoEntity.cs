namespace UtmMarket.Infrastructure.Models.Data;

/// <summary>
/// Representa la entidad de base de datos para la tabla 'Producto'.
/// Optimizado para Native AOT y mapeo manual sin reflexión.
/// </summary>
/// <param name="ProductoID">Identificador único del producto.</param>
/// <param name="SKU">Clave de stock única del producto.</param>
public partial class ProductoEntity(int ProductoID, string SKU)
{
    public int ProductoID { get; init; } = ProductoID;
    public string SKU { get; init; } = SKU;

    public string Nombre { get; set; } = string.Empty;
    public string? Marca { get; set; }

    public decimal Precio
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentOutOfRangeException(nameof(Precio), "El precio no puede ser negativo.") : value;
    }

    public int Stock
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentOutOfRangeException(nameof(Stock), "El stock no puede ser negativo.") : value;
    }
}
