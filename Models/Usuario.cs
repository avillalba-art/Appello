using System.ComponentModel.DataAnnotations;

namespace Appello.Web.Models;

/// <summary>
/// Personal de Appello con acceso al panel de administración.
/// También sirve para registrar quién da seguimiento a cada cliente.
/// </summary>
public class Usuario
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string CorreoElectronico { get; set; } = string.Empty;

    /// <summary>Hash PBKDF2 de la contraseña (nunca se guarda la contraseña en texto).</summary>
    [StringLength(200)]
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Rol de acceso. Por ahora solo "Administrador".</summary>
    [Required, StringLength(30)]
    public string Rol { get; set; } = "Administrador";

    // Clientes que atiende este usuario
    public List<Cliente> Clientes { get; set; } = new();
}
