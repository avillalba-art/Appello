namespace Appello.Web.Services;

/// <summary>Resultado simple de una operación: éxito o mensaje de error para mostrar al usuario.</summary>
public record ResultadoOperacion(bool Exito, string? Error = null);
