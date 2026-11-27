namespace Appello.Web.Models;

/// <summary>
/// Tabla intermedia de la relación muchos a muchos entre Cliente e Interes.
/// Su llave primaria es compuesta (ClienteId + InteresId): un cliente no puede
/// tener dos veces el mismo interés.
/// </summary>
public class ClienteInteres
{
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public int InteresId { get; set; }
    public Interes? Interes { get; set; }
}
