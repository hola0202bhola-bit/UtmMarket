namespace UtmMarket.Infrastructure.Persistence;

using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Implementación de la factoría de conexiones para SQL Server.
/// Utiliza capacidades de C# 14 para validación eficiente.
/// </summary>
public class SqlConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    private string ConnectionString
    {
        get => field ?? throw new InvalidOperationException("La cadena de conexión no ha sido inicializada.");
        init
        {
            if (string.IsNullOrWhiteSpace(value)) 
                throw new ArgumentException("La cadena de conexión no puede estar vacía.");
            field = value;
        }
    } = configuration.GetConnectionString("DefaultConnection") 
        ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");

    /// <summary>
    /// Crea, abre y retorna una conexión a SQL Server.
    /// </summary>
    public async Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
