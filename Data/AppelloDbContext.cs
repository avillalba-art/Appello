using Appello.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Appello.Web.Data;

public class AppelloDbContext : DbContext
{
    public AppelloDbContext(DbContextOptions<AppelloDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<TipoCliente> TiposCliente => Set<TipoCliente>();
    public DbSet<Interes> Intereses => Set<Interes>();
    public DbSet<ClienteInteres> ClienteIntereses => Set<ClienteInteres>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // --- Cliente <-> Interes (muchos a muchos con tabla intermedia explícita) ---
        mb.Entity<ClienteInteres>().HasKey(ci => new { ci.ClienteId, ci.InteresId });

        mb.Entity<ClienteInteres>()
            .HasOne(ci => ci.Cliente)
            .WithMany(c => c.ClienteIntereses)
            .HasForeignKey(ci => ci.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        mb.Entity<ClienteInteres>()
            .HasOne(ci => ci.Interes)
            .WithMany(i => i.ClienteIntereses)
            .HasForeignKey(ci => ci.InteresId)
            .OnDelete(DeleteBehavior.Cascade);

        // --- Cliente -> TipoCliente (muchos a uno). No se puede borrar un tipo en uso. ---
        mb.Entity<Cliente>()
            .HasOne(c => c.TipoCliente)
            .WithMany(t => t.Clientes)
            .HasForeignKey(c => c.TipoClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // --- Cliente -> Usuario (vendedor, opcional). Si se borra el usuario, queda sin asignar. ---
        mb.Entity<Cliente>()
            .HasOne(c => c.Vendedor)
            .WithMany(u => u.Clientes)
            .HasForeignKey(c => c.UsuarioId)
            .OnDelete(DeleteBehavior.SetNull);

        // --- Evitar duplicados: correo y teléfono únicos ---
        mb.Entity<Cliente>().HasIndex(c => c.CorreoElectronico).IsUnique();
        mb.Entity<Cliente>().HasIndex(c => c.Telefono).IsUnique();
        mb.Entity<Usuario>().HasIndex(u => u.CorreoElectronico).IsUnique();
        mb.Entity<TipoCliente>().HasIndex(t => t.Nombre).IsUnique();
        mb.Entity<Interes>().HasIndex(i => i.Nombre).IsUnique();

        // --- Datos iniciales (catálogos de la especificación) ---
        mb.Entity<TipoCliente>().HasData(
            new TipoCliente { Id = 1, Nombre = "VIP" },
            new TipoCliente { Id = 2, Nombre = "Regular" },
            new TipoCliente { Id = 3, Nombre = "Potencial" },
            new TipoCliente { Id = 4, Nombre = "Inactivo" });

        mb.Entity<Interes>().HasData(
            new Interes { Id = 1, Nombre = "Ropa de dama" },
            new Interes { Id = 2, Nombre = "Ropa de caballero" },
            new Interes { Id = 3, Nombre = "Calzado" },
            new Interes { Id = 4, Nombre = "Accesorios" },
            new Interes { Id = 5, Nombre = "Ropa infantil" });

        // El administrador inicial no se siembra aquí porque necesita contraseña:
        // lo crea DatosIniciales.AsegurarAdministradorAsync al arrancar la aplicación.
    }
}
