namespace UtmMarket.Infrastructure.Models.Data;

/// <summary>
/// Representa la entidad de base de datos para la tabla 'Cliente'.
/// Optimizado para Native AOT y mapeo manual sin reflexión.
/// </summary>
/// <param name="ClienteID">Identificador único del cliente.</param>
/// <param name="Email">Correo electrónico del cliente (Único).</param>
public partial class ClienteEntity(int ClienteID, string Email)
{
    public int ClienteID { get; init; } = ClienteID;
    public string Email { get; init; } = Email;

    public string NombreCompleto { get; set; } = string.Empty;
    public bool EsActivo { get; set; } = true;
}
