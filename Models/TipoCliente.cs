using System.ComponentModel.DataAnnotations;

namespace Appello.Web.Models;

/// <summary>Clasificación del cliente: VIP, Regular, Potencial o Inactivo.</summary>
public class TipoCliente
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Nombre { get; set; } = string.Empty;

    // Relación uno a muchos: un tipo tiene muchos clientes
    public List<Cliente> Clientes { get; set; } = new();
}
