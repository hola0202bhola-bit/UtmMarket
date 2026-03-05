namespace UtmMarket.Infrastructure.Repositories;

using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Infrastructure.Mappers;
using UtmMarket.Infrastructure.Models.Data;
using UtmMarket.Infrastructure.Persistence;

/// <summary>
/// Implementación del repositorio de clientes optimizada para Native AOT.
/// Utiliza mapeo manual con SqlDataReader para evitar la reflexión y garantizar alto rendimiento en .NET 10.
/// </summary>
public class ClientRepositoryImpl(IDbConnectionFactory connectionFactory) : IClientRepository
{
    private readonly IDbConnectionFactory _connectionFactory = connectionFactory;

    public async IAsyncEnumerable<Client> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        const string sql = "SELECT ClienteID, NombreCompleto, Email, EsActivo FROM Cliente ORDER BY NombreCompleto";

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        const string sql = "SELECT ClienteID, NombreCompleto, Email, EsActivo FROM Cliente WHERE ClienteID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (await reader.ReadAsync(cancellationToken))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async Task<Client?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        const string sql = "SELECT ClienteID, NombreCompleto, Email, EsActivo FROM Cliente WHERE Email = @email";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@email", email);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (await reader.ReadAsync(cancellationToken))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    public async IAsyncEnumerable<Client> FindAsync(ClientFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        
        var sql = "SELECT ClienteID, NombreCompleto, Email, EsActivo FROM Cliente WHERE 1=1";
        
        using var command = new SqlCommand();
        command.Connection = connection;

        if (!string.IsNullOrWhiteSpace(filter.Nombre))
        {
            sql += " AND NombreCompleto LIKE @nombre";
            command.Parameters.AddWithValue("@nombre", $"%{filter.Nombre}%");
        }

        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            sql += " AND Email = @email";
            command.Parameters.AddWithValue("@email", filter.Email);
        }

        if (filter.EsActivo.HasValue)
        {
            sql += " AND EsActivo = @activo";
            command.Parameters.AddWithValue("@activo", filter.EsActivo.Value);
        }

        command.CommandText = sql;
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain();
        }
    }

    public async Task<int> AddAsync(Client client, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        const string sql = @"
            INSERT INTO Cliente (NombreCompleto, Email, EsActivo)
            VALUES (@nombre, @email, @activo);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        var entity = client.ToEntity();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@nombre", entity.NombreCompleto);
        command.Parameters.AddWithValue("@email", entity.Email);
        command.Parameters.AddWithValue("@activo", entity.EsActivo);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return (int)(result ?? 0);
    }

    public async Task<bool> UpdateAsync(Client client, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        const string sql = @"
            UPDATE Cliente 
            SET NombreCompleto = @nombre, Email = @email, EsActivo = @activo
            WHERE ClienteID = @id";

        var entity = client.ToEntity();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@nombre", entity.NombreCompleto);
        command.Parameters.AddWithValue("@email", entity.Email);
        command.Parameters.AddWithValue("@activo", entity.EsActivo);
        command.Parameters.AddWithValue("@id", entity.ClienteID);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    public async Task<bool> UpdateStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        const string sql = "UPDATE Cliente SET EsActivo = @activo WHERE ClienteID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@activo", isActive);
        command.Parameters.AddWithValue("@id", id);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync(cancellationToken);
        const string sql = "DELETE FROM Cliente WHERE ClienteID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    /// <summary>
    /// Mapeo manual de SqlDataReader a ClienteEntity para garantizar compatibilidad con Native AOT.
    /// Evita el uso de reflexión en tiempo de ejecución.
    /// </summary>
    private static ClienteEntity MapFromReader(SqlDataReader reader)
    {
        return new ClienteEntity(
            reader.GetInt32(0),
            reader.GetString(2)
        )
        {
            NombreCompleto = reader.GetString(1),
            EsActivo = reader.GetBoolean(3)
        };
    }
}
