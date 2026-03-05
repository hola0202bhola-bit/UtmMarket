namespace UtmMarket.Infrastructure.Persistence;

using System.Data;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Define el contrato para la creación de conexiones a la base de datos.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Crea y abre una nueva conexión de forma asíncrona.
    /// </summary>
    Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
}
