using Appello.Web.Data;
using Appello.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Appello.Web.Services;

public class AuthService : IAuthService
{
    private readonly IDbContextFactory<AppelloDbContext> _factory;

    public AuthService(IDbContextFactory<AppelloDbContext> factory) => _factory = factory;

    public async Task<Cuenta?> ValidarAsync(string correo, string contrasena)
    {
        await using var db = await _factory.CreateDbContextAsync();
        correo = correo.Trim().ToLowerInvariant();

        // 1) Personal de Appello (administradores)
        var usuario = await db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.CorreoElectronico == correo);
        if (usuario is not null && Contrasenas.Verificar(usuario.PasswordHash, contrasena))
            return new Cuenta(usuario.Id, usuario.NombreCompleto, usuario.CorreoElectronico, usuario.Rol);

        // 2) Clientes con cuenta en el sitio
        var cliente = await db.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.CorreoElectronico == correo);
        if (cliente is not null && Contrasenas.Verificar(cliente.PasswordHash, contrasena))
            return new Cuenta(cliente.Id, cliente.NombreCompleto, cliente.CorreoElectronico, "Cliente");

        return null;
    }

    public async Task<RegistroResultado> RegistrarClienteAsync(string nombre, string telefono, string correo, string contrasena)
    {
        await using var db = await _factory.CreateDbContextAsync();

        nombre = nombre.Trim();
        telefono = telefono.Trim();
        correo = correo.Trim().ToLowerInvariant();

        if (await db.Usuarios.AnyAsync(u => u.CorreoElectronico == correo))
            return new(null, "Ya existe una cuenta con ese correo. Ingresa con tu contraseña.");

        var existente = await db.Clientes.FirstOrDefaultAsync(c => c.CorreoElectronico == correo);
        if (existente is not null)
        {
            // Cliente que la tienda ya había registrado y aún no tiene contraseña:
            // puede activar su cuenta si el teléfono coincide con el que tiene la tienda.
            if (existente.PasswordHash is null && existente.Telefono == telefono)
            {
                existente.PasswordHash = Contrasenas.Crear(contrasena);
                await db.SaveChangesAsync();
                return new(new Cuenta(existente.Id, existente.NombreCompleto, existente.CorreoElectronico, "Cliente"), null);
            }
            return new(null, "Ya existe una cuenta con ese correo. Ingresa con tu contraseña.");
        }

        if (await db.Clientes.AnyAsync(c => c.Telefono == telefono))
            return new(null, "Ese teléfono ya está registrado con otro correo.");

        var potencial = await db.TiposCliente.FirstAsync(t => t.Nombre == "Potencial");
        var cliente = new Cliente
        {
            NombreCompleto = nombre,
            Telefono = telefono,
            CorreoElectronico = correo,
            TipoClienteId = potencial.Id,
            FechaRegistro = DateTime.Now,
            PasswordHash = Contrasenas.Crear(contrasena)
        };

        try
        {
            db.Clientes.Add(cliente);
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return new(null, "No se pudo crear la cuenta. Revisa que el correo y el teléfono no estén ya registrados.");
        }

        return new(new Cuenta(cliente.Id, cliente.NombreCompleto, cliente.CorreoElectronico, "Cliente"), null);
    }
}
