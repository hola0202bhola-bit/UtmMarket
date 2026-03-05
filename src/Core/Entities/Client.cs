namespace UtmMarket.Core.Entities;

/// <summary>
/// Representa un cliente que compra en las "tienditas" de México.
/// </summary>
/// <param name="ClientID">Identificador único del cliente.</param>
/// <param name="NombreCompleto">Nombre completo del cliente.</param>
/// <param name="Email">Correo electrónico del cliente.</param>
public class Client(int ClientID, string NombreCompleto, string Email)
{
    public int ClientID { get; } = ClientID;
    public string NombreCompleto { get; set; } = NombreCompleto;
    public string Email { get; set; } = Email;
    public bool EsActivo { get; set; } = true;
}
