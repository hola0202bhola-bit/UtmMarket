namespace UtmMarket.Infrastructure.Mappers;

using UtmMarket.Core.Entities;
using UtmMarket.Infrastructure.Models.Data;

/// <summary>
/// Mapeador bidireccional para la entidad Cliente y el objeto de dominio Client.
/// Implementado utilizando métodos de extensión para optimización Native AOT.
/// </summary>
public static class ClientMapper
{
    /// <summary>
    /// Transforma una entidad de base de datos <see cref="ClienteEntity"/> en un objeto de dominio <see cref="Client"/>.
    /// </summary>
    /// <returns>Una nueva instancia de <see cref="Client"/>.</returns>
    public static Client ToDomain(this ClienteEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new Client(entity.ClienteID, entity.NombreCompleto, entity.Email)
        {
            EsActivo = entity.EsActivo
        };
    }

    /// <summary>
    /// Transforma un objeto de dominio <see cref="Client"/> en su representación de persistencia <see cref="ClienteEntity"/>.
    /// </summary>
    /// <returns>Una nueva instancia de <see cref="ClienteEntity"/>.</returns>
    public static ClienteEntity ToEntity(this Client client)
    {
        ArgumentNullException.ThrowIfNull(client);

        return new ClienteEntity(client.ClientID, client.Email)
        {
            NombreCompleto = client.NombreCompleto,
            EsActivo = client.EsActivo
        };
    }
}
