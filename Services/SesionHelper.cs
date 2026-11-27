using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Appello.Web.Services;

/// <summary>Inicia sesión (cookie) y calcula a dónde enviar a cada tipo de usuario.</summary>
public static class SesionHelper
{
    public static async Task IniciarAsync(HttpContext http, Cuenta cuenta)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, cuenta.Id.ToString()),
            new(ClaimTypes.Name, cuenta.Nombre),
            new(ClaimTypes.Email, cuenta.Correo),
            new(ClaimTypes.Role, cuenta.Rol)
        };
        var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await http.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identidad),
            new AuthenticationProperties { IsPersistent = true });
    }

    public static string DestinoInicial(Cuenta cuenta) =>
        cuenta.Rol == "Administrador" ? "/admin" : "/mi-cuenta";

    /// <summary>Solo se aceptan rutas internas del sitio como destino (evita redirecciones a otros dominios).</summary>
    public static bool EsRutaLocal(string? url) =>
        !string.IsNullOrEmpty(url) && url.StartsWith('/') && !url.StartsWith("//") && !url.StartsWith("/\\");
}
