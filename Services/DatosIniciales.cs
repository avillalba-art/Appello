using Appello.Web.Data;
using Appello.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Appello.Web.Services;

public static class DatosIniciales
{
    /// <summary>
    /// Si no existe ningún administrador, crea el primero con los datos de la sección
    /// "AdminInicial" de appsettings.json. Cambia esa contraseña antes de publicar el sitio.
    /// </summary>
    public static async Task AsegurarAdministradorAsync(IServiceProvider servicios, IConfiguration config)
    {
        var factory = servicios.GetRequiredService<IDbContextFactory<AppelloDbContext>>();
        await using var db = await factory.CreateDbContextAsync();

        if (await db.Usuarios.AnyAsync(u => u.Rol == "Administrador" && u.PasswordHash != "")) return;

        var correo = (config["AdminInicial:Correo"] ?? "admin@appello.mx").Trim().ToLowerInvariant();
        var contrasena = config["AdminInicial:Contrasena"] ?? "Appello2026!";

        db.Usuarios.Add(new Usuario
        {
            NombreCompleto = config["AdminInicial:Nombre"] ?? "Administrador Appello",
            CorreoElectronico = correo,
            PasswordHash = Contrasenas.Crear(contrasena),
            Rol = "Administrador"
        });
        await db.SaveChangesAsync();
    }
}
