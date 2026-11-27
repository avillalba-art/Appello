namespace Appello.Web.Services;

/// <summary>Persona autenticada. Rol: "Administrador" o "Cliente".</summary>
public record Cuenta(int Id, string Nombre, string Correo, string Rol);

public record RegistroResultado(Cuenta? Cuenta, string? Error);

public interface IAuthService
{
    /// <summary>Devuelve la cuenta si el correo y la contraseña son correctos; si no, null.</summary>
    Task<Cuenta?> ValidarAsync(string correo, string contrasena);

    /// <summary>Crea la cuenta de un cliente nuevo (tipo "Potencial") o activa la de uno registrado por el personal.</summary>
    Task<RegistroResultado> RegistrarClienteAsync(string nombre, string telefono, string correo, string contrasena);
}
