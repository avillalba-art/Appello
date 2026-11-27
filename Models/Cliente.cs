using System.ComponentModel.DataAnnotations;

namespace Appello.Web.Models;

/// <summary>Cliente de la boutique Appello.</summary>
public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Escribe entre 3 y 150 caracteres.")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Escribe el teléfono a 10 dígitos, sin espacios ni guiones.")]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "Escribe un correo válido, por ejemplo nombre@correo.com.")]
    [StringLength(150)]
    public string CorreoElectronico { get; set; } = string.Empty;

    // Llave foránea hacia TipoCliente (muchos a uno)
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un tipo de cliente.")]
    public int TipoClienteId { get; set; }
    public TipoCliente? TipoCliente { get; set; }

    // Llave foránea opcional hacia Usuario (vendedor que da seguimiento)
    public int? UsuarioId { get; set; }
    public Usuario? Vendedor { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    /// <summary>Hash de la contraseña si el cliente creó su cuenta en el sitio; null si solo lo registró el personal.</summary>
    [StringLength(200)]
    public string? PasswordHash { get; set; }

    // Relación muchos a muchos con Interes
    public List<ClienteInteres> ClienteIntereses { get; set; } = new();
}
