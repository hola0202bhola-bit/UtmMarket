namespace UtmMarket.Core.Repositories;

using UtmMarket.Core.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Criterios de filtrado para la búsqueda de clientes.
/// Implementado como un record para inmutabilidad y compatibilidad con Native AOT.
/// </summary>
/// <param name="Nombre">Filtro por nombre (búsqueda parcial).</param>
/// <param name="Email">Filtro por correo electrónico exacto.</param>
/// <param name="EsActivo">Filtro por estado de actividad.</param>
public record ClientFilter(
    string? Nombre = null,
    string? Email = null,
    bool? EsActivo = null);

/// <summary>
/// Define el contrato de persistencia para la entidad Client.
/// Sigue los principios de Clean Architecture operando exclusivamente con objetos de dominio.
/// </summary>
public interface IClientRepository
{
    /// <summary>
    /// Recupera todos los clientes mediante streaming asíncrono.
    /// Optimiza el uso de memoria en aplicaciones de consola al procesar registros uno a uno.
    /// </summary>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>Un flujo asíncrono de clientes.</returns>
    IAsyncEnumerable<Client> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca un cliente por su identificador único.
    /// </summary>
    /// <param name="id">ID del cliente en la base de datos.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>El cliente si existe; de lo contrario, null.</returns>
    Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca un cliente por su correo electrónico (único).
    /// </summary>
    /// <param name="email">Correo electrónico del cliente.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>El cliente si existe; de lo contrario, null.</returns>
    Task<Client?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca clientes que coincidan con los criterios especificados.
    /// </summary>
    /// <param name="filter">Objeto con los parámetros de búsqueda.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>Un flujo asíncrono de clientes que coinciden con el filtro.</returns>
    IAsyncEnumerable<Client> FindAsync(ClientFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Registra un nuevo cliente en el sistema.
    /// </summary>
    /// <param name="client">Objeto de dominio a persistir.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>El ID generado para el nuevo cliente.</returns>
    Task<int> AddAsync(Client client, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza la información de un cliente existente.
    /// </summary>
    /// <param name="client">Objeto de dominio con los cambios.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>True si la actualización fue exitosa.</returns>
    Task<bool> UpdateAsync(Client client, CancellationToken cancellationToken = default);

    /// <summary>
    /// Realiza una actualización atómica del estado de actividad de un cliente.
    /// </summary>
    /// <param name="id">ID del cliente.</param>
    /// <param name="isActive">Nuevo estado de actividad.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>True si el estado fue actualizado.</returns>
    Task<bool> UpdateStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina un cliente del sistema (Soft Delete o Hard Delete según implementación).
    /// </summary>
    /// <param name="id">ID del cliente a eliminar.</param>
    /// <param name="cancellationToken">Token para cancelación de la operación.</param>
    /// <returns>True si la operación fue exitosa.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
