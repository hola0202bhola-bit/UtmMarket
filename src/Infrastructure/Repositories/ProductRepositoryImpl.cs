namespace UtmMarket.Infrastructure.Repositories;

using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Infrastructure.Mappers;
using UtmMarket.Infrastructure.Models.Data;
using UtmMarket.Infrastructure.Persistence;

/// <summary>
/// Implementación del repositorio de productos optimizada para Native AOT.
/// Utiliza mapeo manual con SqlDataReader para evitar la reflexión.
/// </summary>
public class ProductRepositoryImpl(IDbConnectionFactory connectionFactory) : IProductRepository
{
    private readonly IDbConnectionFactory _connectionFactory = connectionFactory;

    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto";
        
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE ProductoID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async IAsyncEnumerable<Product> FindAsync(ProductFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        
        var sql = new System.Text.StringBuilder("SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE 1=1");
        var parameters = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            sql.Append(" AND Nombre LIKE @name");
            parameters.Add(new SqlParameter("@name", $"%{filter.Name}%"));
        }

        if (!string.IsNullOrWhiteSpace(filter.SKU))
        {
            sql.Append(" AND SKU = @sku");
            parameters.Add(new SqlParameter("@sku", filter.SKU));
        }

        if (filter.MinPrice.HasValue)
        {
            sql.Append(" AND Precio >= @minPrice");
            parameters.Add(new SqlParameter("@minPrice", filter.MinPrice.Value));
        }

        if (filter.MaxPrice.HasValue)
        {
            sql.Append(" AND Precio <= @maxPrice");
            parameters.Add(new SqlParameter("@maxPrice", filter.MaxPrice.Value));
        }

        if (filter.MaxStock.HasValue)
        {
            sql.Append(" AND Stock <= @maxStock");
            parameters.Add(new SqlParameter("@maxStock", filter.MaxStock.Value));
        }

        using var command = new SqlCommand(sql.ToString(), connection);
        command.Parameters.AddRange(parameters.ToArray());

        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task<int> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        const string sql = @"
            INSERT INTO Producto (Nombre, SKU, Marca, Precio, Stock)
            VALUES (@nombre, @sku, @marca, @precio, @stock);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        var entity = product.ToEntity();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@sku", entity.SKU);
        command.Parameters.AddWithValue("@marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return (int)(result ?? 0);
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        const string sql = @"
            UPDATE Producto 
            SET Nombre = @nombre, SKU = @sku, Marca = @marca, Precio = @precio, Stock = @stock
            WHERE ProductoID = @id";

        var entity = product.ToEntity();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", entity.ProductoID);
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@sku", entity.SKU);
        command.Parameters.AddWithValue("@marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        var rows = await command.ExecuteNonQueryAsync(cancellationToken);
        return rows > 0;
    }

    public async Task<bool> UpdateStockAsync(int id, int newStock, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        const string sql = "UPDATE Producto SET Stock = @stock WHERE ProductoID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@stock", newStock);

        var rows = await command.ExecuteNonQueryAsync(cancellationToken);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        const string sql = "DELETE FROM Producto WHERE ProductoID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        var rows = await command.ExecuteNonQueryAsync(cancellationToken);
        return rows > 0;
    }

    /// <summary>
    /// Mapeo manual de SqlDataReader a ProductoEntity para evitar reflexión.
    /// </summary>
    private static ProductoEntity MapFromReader(SqlDataReader reader)
    {
        return new ProductoEntity(
            reader.GetInt32(0),
            reader.GetString(2)
        )
        {
            Nombre = reader.GetString(1),
            Marca = reader.IsDBNull(3) ? null : reader.GetString(3),
            Precio = reader.GetDecimal(4),
            Stock = reader.GetInt32(5)
        };
    }
}
