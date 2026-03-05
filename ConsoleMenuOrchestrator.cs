using Microsoft.Extensions.DependencyInjection;
using UtmMarket.Core.Entities;
using UtmMarket.Core.UseCases;
using System.Text;

namespace UtmMarket;

/// <summary>
/// Orquestador profesional del menú de consola para UtmMarket.
/// Implementa la lógica de interacción y validación de usuario.
/// </summary>
public class ConsoleMenuOrchestrator(IServiceProvider serviceProvider)
{
    private static readonly byte[] Divider = "========================================================="u8.ToArray();

    public async Task RunAsync(CancellationToken ct)
    {
        bool exit = false;

        while (!exit)
        {
            Console.Clear();
            Console.WriteLine($"""
                {Encoding.UTF8.GetString(Divider)}
                          UTM MARKET - SISTEMA DE GESTIÓN (v10.0)
                {Encoding.UTF8.GetString(Divider)}
                1. Consultar todos los productos.
                2. Consultar todos los clientes.
                3. Consultar producto por ID (Entero).
                4. Consultar cliente por ID (Entero).
                5. Registrar nuevo producto.
                6. Registrar nuevo cliente.
                7. Registrar una venta y descontar stock.
                8. Consultar historial de ventas.
                9. Salir.
                {Encoding.UTF8.GetString(Divider)}
                """);
            Console.Write("Seleccione una opción: ");

            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    await ListarTodosProductosAsync(ct);
                    break;
                case "2":
                    await ListarTodosClientesAsync(ct);
                    break;
                case "3":
                    await BuscarProductoPorIdAsync(ct);
                    break;
                case "4":
                    await BuscarClientePorIdAsync(ct);
                    break;
                case "5":
                    await RegistrarProductoAsync(ct);
                    break;
                case "6":
                    await RegistrarClienteAsync(ct);
                    break;
                case "7":
                    await RegistrarVentaAsync(ct);
                    break;
                case "8":
                    await ListarHistorialVentasAsync(ct);
                    break;
                case "9":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Presione cualquier tecla para reintentar...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    #region Consultas

    private async Task ListarTodosProductosAsync(CancellationToken ct)
    {
        using var scope = serviceProvider.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<IGetAllProductsUseCase>();

        Console.WriteLine("\n--- LISTA DE PRODUCTOS ---");
        Console.WriteLine($"{"ID",-5} | {"SKU",-15} | {"NOMBRE",-30} | {"PRECIO",-10} | {"STOCK",-5}");
        Console.WriteLine(new string('-', 75));

        await foreach (var product in useCase.ExecuteAsync(ct))
        {
            Console.WriteLine($"{product.ProductID,-5} | {product.SKU,-15} | {product.Name,-30} | {product.Price,10:C2} | {product.Stock,5}");
        }

        EsperarTecla();
    }

    private async Task ListarTodosClientesAsync(CancellationToken ct)
    {
        using var scope = serviceProvider.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<IGetAllClientsUseCase>();

        Console.WriteLine("\n--- LISTA DE CLIENTES ---");
        Console.WriteLine($"{"ID",-5} | {"NOMBRE COMPLETO",-40} | {"EMAIL",-40} | {"ESTADO",-10}");
        Console.WriteLine(new string('-', 100));

        await foreach (var client in useCase.ExecuteAsync(ct))
        {
            Console.WriteLine($"{client.ClientID,-5} | {client.NombreCompleto,-40} | {client.Email,-40} | {(client.EsActivo ? "Activo" : "Inactivo"),-10}");
        }

        EsperarTecla();
    }

    private async Task BuscarProductoPorIdAsync(CancellationToken ct)
    {
        int id = SolicitarEntero("\nIngrese el ID del Producto: ");

        using var scope = serviceProvider.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<IGetProductByIdUseCase>();

        var product = await useCase.ExecuteAsync(id, ct);

        if (product == null)
        {
            Console.WriteLine("Producto no encontrado.");
        }
        else
        {
            Console.WriteLine($"""
                ---------------------------------
                ID:      {product.ProductID}
                SKU:     {product.SKU}
                Nombre:  {product.Name}
                Marca:   {product.Brand}
                Precio:  {product.Price:C2}
                Stock:   {product.Stock}
                ---------------------------------
                """);
        }

        EsperarTecla();
    }

    private async Task BuscarClientePorIdAsync(CancellationToken ct)
    {
        int id = SolicitarEntero("\nIngrese el ID del Cliente: ");

        using var scope = serviceProvider.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<IGetClientByIdUseCase>();

        var client = await useCase.ExecuteAsync(id, ct);

        if (client == null)
        {
            Console.WriteLine("Cliente no encontrado.");
        }
        else
        {
            Console.WriteLine($"""
                ---------------------------------
                ID:      {client.ClientID}
                Nombre:  {client.NombreCompleto}
                Email:   {client.Email}
                Estado:  {(client.EsActivo ? "Activo" : "Inactivo")}
                ---------------------------------
                """);
        }

        EsperarTecla();
    }

    #endregion

    #region Registros

    private async Task RegistrarProductoAsync(CancellationToken ct)
    {
        Console.WriteLine("\n--- REGISTRAR NUEVO PRODUCTO ---");

        string name = SolicitarCadena("Nombre: ");
        string sku = SolicitarCadena("SKU: ");
        string brand = SolicitarCadena("Marca: ");
        decimal price = SolicitarDecimal("Precio: ");
        int stock = SolicitarEntero("Stock Inicial: ");

        var newProduct = new Product(0, name, sku)
        {
            Brand = brand,
            Price = price,
            Stock = stock
        };

        using var scope = serviceProvider.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<ICreateProductUseCase>();

        try
        {
            int newId = await useCase.ExecuteAsync(newProduct, ct);
            Console.WriteLine($"\n¡Éxito! Producto registrado con ID: {newId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }

        EsperarTecla();
    }

    private async Task RegistrarClienteAsync(CancellationToken ct)
    {
        Console.WriteLine("\n--- REGISTRAR NUEVO CLIENTE ---");

        string name = SolicitarCadena("Nombre Completo: ");
        string email = SolicitarCadena("Email: ");

        var newClient = new Client(0, name, email);

        using var scope = serviceProvider.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<ICreateClientUseCase>();

        try
        {
            int newId = await useCase.ExecuteAsync(newClient, ct);
            Console.WriteLine($"\n¡Éxito! Cliente registrado con ID: {newId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }

        EsperarTecla();
    }

    private async Task RegistrarVentaAsync(CancellationToken ct)
    {
        Console.WriteLine("\n--- REGISTRAR NUEVA VENTA ---");
        
        string folio = "V-" + DateTime.Now.ToString("yyyyMMddHHmmss");
        Console.WriteLine($"Folio generado: {folio}");

        var sale = new Sale(0, folio);
        bool adding = true;

        using var scope = serviceProvider.CreateScope();
        var getProductUseCase = scope.ServiceProvider.GetRequiredService<IGetProductByIdUseCase>();
        var createSaleUseCase = scope.ServiceProvider.GetRequiredService<ICreateSaleUseCase>();
        var updateStockUseCase = scope.ServiceProvider.GetRequiredService<IUpdateProductStockUseCase>();

        while (adding)
        {
            int prodId = SolicitarEntero("ID del Producto (0 para terminar): ");
            if (prodId == 0)
            {
                if (sale.Details.Count > 0) adding = false;
                else Console.WriteLine("Debe agregar al menos un producto.");
                continue;
            }

            var product = await getProductUseCase.ExecuteAsync(prodId, ct);
            if (product == null)
            {
                Console.WriteLine("Producto no encontrado.");
                continue;
            }

            int qty = SolicitarEntero($"Cantidad (Disponible: {product.Stock}): ");
            if (qty <= 0)
            {
                Console.WriteLine("La cantidad debe ser mayor a cero.");
                continue;
            }

            if (qty > product.Stock)
            {
                Console.WriteLine("No hay suficiente stock.");
                continue;
            }

            sale.Details.Add(new SaleDetail(product, qty));
            Console.WriteLine($"Agregado: {product.Name} x{qty} - {product.Price * qty:C2}");
        }

        try
        {
            Console.WriteLine($"Total de la venta: {sale.TotalSale:C2}");
            Console.Write("¿Confirmar venta? (S/N): ");
            if (Console.ReadLine()?.ToUpper() == "S")
            {
                var createdSale = await createSaleUseCase.ExecuteAsync(sale, ct);
                
                // Descontar stock
                foreach (var detail in sale.Details)
                {
                    int newStock = detail.Product.Stock - detail.Quantity;
                    await updateStockUseCase.ExecuteAsync(detail.ProductID, newStock, ct);
                }

                Console.WriteLine($"\n¡Venta realizada con éxito! ID: {createdSale.SaleID}");
            }
            else
            {
                Console.WriteLine("\nVenta cancelada.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError al procesar la venta: {ex.Message}");
        }

        EsperarTecla();
    }

    private async Task ListarHistorialVentasAsync(CancellationToken ct)
    {
        using var scope = serviceProvider.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<IFetchAllSalesUseCase>();

        Console.WriteLine("\n--- HISTORIAL DE VENTAS ---");
        Console.WriteLine($"{"ID",-5} | {"FOLIO",-20} | {"FECHA",-20} | {"ART.",-5} | {"TOTAL",-12} | {"ESTADO",-10}");
        Console.WriteLine(new string('-', 85));

        await foreach (var sale in useCase.ExecuteAsync(ct))
        {
            Console.WriteLine($"{sale.SaleID,-5} | {sale.Folio,-20} | {sale.SaleDate,-20:g} | {sale.TotalItems,5} | {sale.TotalSale,12:C2} | {sale.Status,-10}");
        }

        EsperarTecla();
    }

    #endregion

    #region Helpers de Validación

    private string SolicitarCadena(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(value)) return value;
            Console.WriteLine("Error: El valor no puede estar vacío.");
        }
    }

    private decimal SolicitarDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal value) && value >= 0) return value;
            Console.WriteLine("Error: Ingrese un número decimal válido (>= 0).");
        }
    }

    private int SolicitarEntero(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= 0) return value;
            Console.WriteLine("Error: Ingrese un número entero válido (>= 0).");
        }
    }

    private void EsperarTecla()
    {
        Console.WriteLine("\nPresione cualquier tecla para regresar...");
        Console.ReadKey();
    }

    #endregion
}
