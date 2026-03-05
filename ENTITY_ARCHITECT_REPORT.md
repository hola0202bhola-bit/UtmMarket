# Reporte de Arquitectura de Entidades - UtmMarket

## 1. Definición del Estatus de Venta (Enum)

Se ha definido un enumerador para gestionar el ciclo de vida de las transacciones:

```csharp
public enum SaleStatus
{
    Pending,
    Completed,
    Cancelled,
    Refunded
}
```

## 2. Código Fuente de Entidades de Dominio

### Product.cs
```csharp
public class Product(int ProductID, string Name, string SKU)
{
    public int ProductID { get; } = ProductID;
    public string Name { get; set; } = Name;
    public string SKU { get; set; } = SKU;
    public string Brand { get; set; } = string.Empty;

    public decimal Price
    {
        get => field;
        set
        {
            if (value < 0) throw new ArgumentException("El precio no puede ser negativo.");
            field = value;
        }
    }

    public int Stock
    {
        get => field;
        set
        {
            if (value < 0) throw new ArgumentException("El stock no puede ser negativo.");
            field = value;
        }
    }
}
```

### SaleDetail.cs
```csharp
public class SaleDetail(Product Product, int Quantity)
{
    public Product Product { get; } = Product;
    public int Quantity { get; set; } = Quantity > 0 ? Quantity : throw new ArgumentException("La cantidad debe ser mayor a cero.");
    public decimal UnitPrice { get; init; } = Product.Price;
    public decimal TotalDetail => UnitPrice * Quantity;
}
```

### Sale.cs
```csharp
public class Sale(int SaleID, string Folio)
{
    public int SaleID { get; } = SaleID;
    public string Folio { get; init; } = Folio;
    public DateTime SaleDate { get; init; } = DateTime.Now;
    public SaleStatus Status { get; set; } = SaleStatus.Pending;
    public List<SaleDetail> Details { get; init; } = [];

    public int TotalItems => Details.Sum(d => d.Quantity);
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);
}
```

## 3. Beneficios de la palabra clave `field` (C# 14)

El uso de `field` en las propiedades `Price` y `Stock` de la entidad `Product` ha permitido:

1.  **Reducción de Boilerplate**: No es necesario declarar manualmente campos privados como `private decimal _price;`. El compilador gestiona el almacenamiento automáticamente.
2.  **Encapsulamiento Limpio**: Permite añadir lógica de validación (como evitar valores negativos) directamente en el bloque `set` sin sacrificar la legibilidad de la propiedad auto-implementada.
3.  **Compatibilidad Native AOT**: Al ser una característica de azúcar sintáctico que el compilador traduce a IL estándar, no introduce reflexión ni sobrecarga en tiempo de ejecución, manteniendo el binario ligero y optimizado.

## 4. Pureza del Dominio
Las entidades se han implementado como **POCOs** puros, cumpliendo con los requisitos de:
- Cero dependencias de `System.Data` o `Dapper`.
- Uso de **Primary Constructors** para una inicialización concisa e inmutable de campos clave.
- Preparadas para **Native AOT** mediante el uso de tipos simples y lógica determinista.
