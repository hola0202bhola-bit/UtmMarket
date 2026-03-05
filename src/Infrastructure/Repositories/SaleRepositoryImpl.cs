namespace UtmMarket.Infrastructure.Repositories;

using Microsoft.Data.SqlClient;
using System;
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
/// Implementation of the Sale repository optimized for Native AOT.
/// Uses manual SqlDataReader mapping and efficient JOINS to prevent N+1 issues.
/// </summary>
public class SaleRepositoryImpl(IDbConnectionFactory connectionFactory) : ISaleRepository
{
    private readonly IDbConnectionFactory _connectionFactory = connectionFactory;

    private const string BaseSelectSql = @"
        SELECT 
            v.VentaID, v.Folio, v.FechaVenta, v.TotalArticulos, v.TotalVenta, v.Estatus,
            dv.DetalleID, dv.PrecioUnitario, dv.Cantidad, dv.TotalDetalle,
            p.ProductoID, p.Nombre, p.SKU, p.Marca, p.Precio, p.Stock
        FROM Venta v
        LEFT JOIN DetalleVenta dv ON v.VentaID = dv.VentaID
        LEFT JOIN Producto p ON dv.ProductoID = p.ProductoID";

    public async IAsyncEnumerable<Sale> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        string sql = $"{BaseSelectSql} ORDER BY v.VentaID";
        
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        Sale? currentSale = null;

        while (await reader.ReadAsync(cancellationToken))
        {
            int saleId = reader.GetInt32(0);

            if (currentSale == null || currentSale.SaleID != saleId)
            {
                if (currentSale != null) yield return currentSale;
                currentSale = MapSaleFromReader(reader);
            }

            if (!reader.IsDBNull(6)) // If DetalleID is not null
            {
                var product = MapProductFromReader(reader, 10);
                var detailEntity = MapDetailFromReader(reader, 6, saleId);
                currentSale.Details.Add(detailEntity.ToDomain(product.ToDomain()));
            }
        }

        if (currentSale != null) yield return currentSale;
    }

    public async Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        string sql = $"{BaseSelectSql} WHERE v.VentaID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        Sale? sale = null;

        while (await reader.ReadAsync(cancellationToken))
        {
            if (sale == null)
            {
                sale = MapSaleFromReader(reader);
            }

            if (!reader.IsDBNull(6))
            {
                var product = MapProductFromReader(reader, 10);
                var detailEntity = MapDetailFromReader(reader, 6, id);
                sale.Details.Add(detailEntity.ToDomain(product.ToDomain()));
            }
        }

        return sale;
    }

    public async IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        
        var sqlBuilder = new System.Text.StringBuilder(BaseSelectSql);
        sqlBuilder.Append(" WHERE 1=1");
        var parameters = new List<SqlParameter>();

        if (filter.StartDate.HasValue)
        {
            sqlBuilder.Append(" AND v.FechaVenta >= @start");
            parameters.Add(new SqlParameter("@start", filter.StartDate.Value));
        }

        if (filter.EndDate.HasValue)
        {
            sqlBuilder.Append(" AND v.FechaVenta <= @end");
            parameters.Add(new SqlParameter("@end", filter.EndDate.Value));
        }

        if (filter.Status.HasValue)
        {
            sqlBuilder.Append(" AND v.Estatus = @status");
            parameters.Add(new SqlParameter("@status", (byte)filter.Status.Value));
        }

        if (!string.IsNullOrWhiteSpace(filter.Folio))
        {
            sqlBuilder.Append(" AND v.Folio LIKE @folio");
            parameters.Add(new SqlParameter("@folio", $"%{filter.Folio}%"));
        }

        sqlBuilder.Append(" ORDER BY v.VentaID");

        using var command = new SqlCommand(sqlBuilder.ToString(), connection);
        command.Parameters.AddRange(parameters.ToArray());

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        Sale? currentSale = null;

        while (await reader.ReadAsync(cancellationToken))
        {
            int saleId = reader.GetInt32(0);

            if (currentSale == null || currentSale.SaleID != saleId)
            {
                if (currentSale != null) yield return currentSale;
                currentSale = MapSaleFromReader(reader);
            }

            if (!reader.IsDBNull(6))
            {
                var product = MapProductFromReader(reader, 10);
                var detailEntity = MapDetailFromReader(reader, 6, saleId);
                currentSale.Details.Add(detailEntity.ToDomain(product.ToDomain()));
            }
        }

        if (currentSale != null) yield return currentSale;
    }

    public async Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        
        // Start transaction for consistency
        using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);
        
        try
        {
            const string sqlVenta = @"
                INSERT INTO Venta (Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus)
                VALUES (@folio, @fecha, @totalArt, @totalVenta, @estatus);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            var ventaEntity = sale.ToEntity();
            using var cmdVenta = new SqlCommand(sqlVenta, connection, (SqlTransaction)transaction);
            cmdVenta.Parameters.AddWithValue("@folio", ventaEntity.Folio);
            cmdVenta.Parameters.AddWithValue("@fecha", ventaEntity.FechaVenta);
            cmdVenta.Parameters.AddWithValue("@totalArt", ventaEntity.TotalArticulos);
            cmdVenta.Parameters.AddWithValue("@totalVenta", ventaEntity.TotalVenta);
            cmdVenta.Parameters.AddWithValue("@estatus", ventaEntity.Estatus);

            int saleId = (int)(await cmdVenta.ExecuteScalarAsync(cancellationToken) ?? 0);

            const string sqlDetail = @"
                INSERT INTO DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                VALUES (@ventaId, @prodId, @precio, @cant, @total);";

            foreach (var detail in sale.Details)
            {
                var detailEntity = detail.ToEntity(saleId);
                using var cmdDetail = new SqlCommand(sqlDetail, connection, (SqlTransaction)transaction);
                cmdDetail.Parameters.AddWithValue("@ventaId", saleId);
                cmdDetail.Parameters.AddWithValue("@prodId", detailEntity.ProductoID);
                cmdDetail.Parameters.AddWithValue("@precio", detailEntity.PrecioUnitario);
                cmdDetail.Parameters.AddWithValue("@cant", detailEntity.Cantidad);
                cmdDetail.Parameters.AddWithValue("@total", detailEntity.TotalDetalle);
                await cmdDetail.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            
            // Return sale with its new ID (simplified)
            return await GetByIdAsync(saleId, cancellationToken) ?? throw new Exception("Error retrieving persisted sale.");
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        try
        {
            const string sqlUpdateVenta = @"
                UPDATE Venta 
                SET FechaVenta = @fecha, TotalArticulos = @totalArt, TotalVenta = @totalVenta, Estatus = @estatus
                WHERE VentaID = @id";

            var entity = sale.ToEntity();
            using var cmdVenta = new SqlCommand(sqlUpdateVenta, connection, (SqlTransaction)transaction);
            cmdVenta.Parameters.AddWithValue("@id", entity.VentaID);
            cmdVenta.Parameters.AddWithValue("@fecha", entity.FechaVenta);
            cmdVenta.Parameters.AddWithValue("@totalArt", entity.TotalArticulos);
            cmdVenta.Parameters.AddWithValue("@totalVenta", entity.TotalVenta);
            cmdVenta.Parameters.AddWithValue("@estatus", entity.Estatus);

            await cmdVenta.ExecuteNonQueryAsync(cancellationToken);

            // Simple update strategy: Delete and Re-insert details
            using var cmdDel = new SqlCommand("DELETE FROM DetalleVenta WHERE VentaID = @id", connection, (SqlTransaction)transaction);
            cmdDel.Parameters.AddWithValue("@id", entity.VentaID);
            await cmdDel.ExecuteNonQueryAsync(cancellationToken);

            const string sqlDetail = @"
                INSERT INTO DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                VALUES (@ventaId, @prodId, @precio, @cant, @total);";

            foreach (var detail in sale.Details)
            {
                var detailEntity = detail.ToEntity(entity.VentaID);
                using var cmdDetail = new SqlCommand(sqlDetail, connection, (SqlTransaction)transaction);
                cmdDetail.Parameters.AddWithValue("@ventaId", entity.VentaID);
                cmdDetail.Parameters.AddWithValue("@prodId", detailEntity.ProductoID);
                cmdDetail.Parameters.AddWithValue("@precio", detailEntity.PrecioUnitario);
                cmdDetail.Parameters.AddWithValue("@cant", detailEntity.Cantidad);
                cmdDetail.Parameters.AddWithValue("@total", detailEntity.TotalDetalle);
                await cmdDetail.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            return true;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            return false;
        }
    }

    public async Task<bool> CancelAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        const string sql = "UPDATE Venta SET Estatus = @status WHERE VentaID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@status", (byte)SaleStatus.Cancelled);

        var rows = await command.ExecuteNonQueryAsync(cancellationToken);
        return rows > 0;
    }

    #region Manual Helpers

    private static Sale MapSaleFromReader(SqlDataReader reader)
    {
        var entity = new VentaEntity(reader.GetInt32(0), reader.GetString(1))
        {
            FechaVenta = reader.GetDateTime(2),
            TotalArticulos = reader.GetInt32(3),
            TotalVenta = reader.GetDecimal(4),
            Estatus = reader.GetByte(5)
        };
        return entity.ToDomain();
    }

    private static DetalleVentaEntity MapDetailFromReader(SqlDataReader reader, int offset, int ventaId)
    {
        return new DetalleVentaEntity(reader.GetInt32(offset), ventaId, reader.GetInt32(offset + 4))
        {
            PrecioUnitario = reader.GetDecimal(offset + 1),
            Cantidad = reader.GetInt32(offset + 2),
            TotalDetalle = reader.GetDecimal(offset + 3)
        };
    }

    private static ProductoEntity MapProductFromReader(SqlDataReader reader, int offset)
    {
        return new ProductoEntity(reader.GetInt32(offset), reader.GetString(offset + 2))
        {
            Nombre = reader.GetString(offset + 1),
            Marca = reader.IsDBNull(offset + 3) ? null : reader.GetString(offset + 3),
            Precio = reader.GetDecimal(offset + 4),
            Stock = reader.GetInt32(offset + 5)
        };
    }

    #endregion
}
