using System.ComponentModel.DataAnnotations;

namespace Appello.Web.Models;

/// <summary>Categoría de compra (Ropa de dama, Calzado, Accesorios...).</summary>
public class Interes
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del interés es obligatorio.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "Escribe entre 3 y 80 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    // Relación muchos a muchos con Cliente, mediante ClienteInteres
    public List<ClienteInteres> ClienteIntereses { get; set; } = new();
}
