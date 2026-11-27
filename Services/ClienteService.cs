using Appello.Web.Data;
using Appello.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Appello.Web.Services;

public class ClienteService : IClienteService
{
    private readonly IDbContextFactory<AppelloDbContext> _factory;

    public ClienteService(IDbContextFactory<AppelloDbContext> factory) => _factory = factory;

    public async Task<List<Cliente>> ObtenerAsync(string? busqueda, int? tipoClienteId, int? interesId)
    {
        await using var db = await _factory.CreateDbContextAsync();

        var consulta = db.Clientes
            .AsNoTracking()
            .Include(c => c.TipoCliente)
            .Include(c => c.ClienteIntereses).ThenInclude(ci => ci.Interes)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var texto = busqueda.Trim();
            consulta = consulta.Where(c => c.NombreCompleto.Contains(texto));
        }
        if (tipoClienteId.HasValue)
            consulta = consulta.Where(c => c.TipoClienteId == tipoClienteId.Value);
        if (interesId.HasValue)
            consulta = consulta.Where(c => c.ClienteIntereses.Any(ci => ci.InteresId == interesId.Value));

        return await consulta.OrderBy(c => c.NombreCompleto).ToListAsync();
    }

    public async Task<Cliente?> ObtenerPorIdAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Clientes
            .AsNoTracking()
            .Include(c => c.TipoCliente)
            .Include(c => c.ClienteIntereses)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<ResultadoOperacion> CrearAsync(Cliente cliente, IEnumerable<int> interesIds)
    {
        await using var db = await _factory.CreateDbContextAsync();

        Normalizar(cliente);
        var duplicado = await BuscarDuplicadoAsync(db, cliente);
        if (duplicado is not null) return new(false, duplicado);

        cliente.FechaRegistro = DateTime.Now;
        cliente.ClienteIntereses = interesIds.Distinct()
            .Select(id => new ClienteInteres { InteresId = id }).ToList();

        db.Clientes.Add(cliente);
        return await GuardarAsync(db);
    }

    public async Task<ResultadoOperacion> ActualizarAsync(Cliente cliente, IEnumerable<int> interesIds)
    {
        await using var db = await _factory.CreateDbContextAsync();

        var existente = await db.Clientes
            .Include(c => c.ClienteIntereses)
            .FirstOrDefaultAsync(c => c.Id == cliente.Id);
        if (existente is null) return new(false, "El cliente ya no existe.");

        Normalizar(cliente);
        var duplicado = await BuscarDuplicadoAsync(db, cliente);
        if (duplicado is not null) return new(false, duplicado);

        existente.NombreCompleto = cliente.NombreCompleto;
        existente.Telefono = cliente.Telefono;
        existente.CorreoElectronico = cliente.CorreoElectronico;
        existente.TipoClienteId = cliente.TipoClienteId;
        existente.UsuarioId = cliente.UsuarioId;

        SincronizarIntereses(existente, interesIds);

        return await GuardarAsync(db);
    }

    public async Task<ResultadoOperacion> EliminarAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var cliente = await db.Clientes.FindAsync(id);
        if (cliente is null) return new(false, "El cliente ya no existe.");

        db.Clientes.Remove(cliente); // los registros de ClienteInteres se borran en cascada
        return await GuardarAsync(db);
    }

    public async Task<List<TipoCliente>> ObtenerTiposAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.TiposCliente.AsNoTracking().OrderBy(t => t.Id).ToListAsync();
    }

    public async Task<List<Interes>> ObtenerInteresesAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Intereses.AsNoTracking().OrderBy(i => i.Nombre).ToListAsync();
    }

    public async Task<List<Usuario>> ObtenerVendedoresAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Usuarios.AsNoTracking().OrderBy(u => u.NombreCompleto).ToListAsync();
    }

    /// <summary>Datos para el panel del administrador: totales, conteo por tipo/interés y últimos registros.</summary>
    public async Task<ResumenClientes> ObtenerResumenAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        var total = await db.Clientes.CountAsync();
        var porTipo = await db.TiposCliente.OrderBy(t => t.Id)
            .Select(t => new ConteoItem(t.Nombre, t.Clientes.Count)).ToListAsync();
        var porInteres = await db.Intereses.OrderBy(i => i.Nombre)
            .Select(i => new ConteoItem(i.Nombre, i.ClienteIntereses.Count)).ToListAsync();
        var recientes = await db.Clientes.AsNoTracking()
            .Include(c => c.TipoCliente)
            .OrderByDescending(c => c.FechaRegistro).Take(5).ToListAsync();

        return new ResumenClientes(total, porTipo, porInteres, recientes);
    }

    /// <summary>
    /// Lo usa el propio cliente en "Mi cuenta": solo puede cambiar nombre, teléfono e intereses.
    /// El tipo de cliente y el vendedor asignado no se tocan.
    /// </summary>
    public async Task<ResultadoOperacion> ActualizarPerfilAsync(int clienteId, string nombre, string telefono, IEnumerable<int> interesIds)
    {
        await using var db = await _factory.CreateDbContextAsync();

        var existente = await db.Clientes
            .Include(c => c.ClienteIntereses)
            .FirstOrDefaultAsync(c => c.Id == clienteId);
        if (existente is null) return new(false, "No encontramos tu cuenta.");

        telefono = telefono.Trim();
        if (await db.Clientes.AnyAsync(x => x.Id != clienteId && x.Telefono == telefono))
            return new(false, "Ese teléfono ya está registrado con otra cuenta.");

        existente.NombreCompleto = nombre.Trim();
        existente.Telefono = telefono;
        SincronizarIntereses(existente, interesIds);

        return await GuardarAsync(db);
    }

    // ---------- Auxiliares ----------

    /// <summary>Quita los intereses que ya no están elegidos y agrega los nuevos.</summary>
    private static void SincronizarIntereses(Cliente existente, IEnumerable<int> interesIds)
    {
        var elegidos = interesIds.Distinct().ToHashSet();
        existente.ClienteIntereses.RemoveAll(ci => !elegidos.Contains(ci.InteresId));
        var actuales = existente.ClienteIntereses.Select(ci => ci.InteresId).ToHashSet();
        foreach (var id in elegidos.Where(id => !actuales.Contains(id)))
            existente.ClienteIntereses.Add(new ClienteInteres { ClienteId = existente.Id, InteresId = id });
    }

    private static void Normalizar(Cliente c)
    {
        c.NombreCompleto = c.NombreCompleto.Trim();
        c.Telefono = c.Telefono.Trim();
        c.CorreoElectronico = c.CorreoElectronico.Trim().ToLowerInvariant();
    }

    /// <summary>Evita registros duplicados: mismo correo o mismo teléfono.</summary>
    private static async Task<string?> BuscarDuplicadoAsync(AppelloDbContext db, Cliente c)
    {
        if (await db.Clientes.AnyAsync(x => x.Id != c.Id && x.CorreoElectronico == c.CorreoElectronico))
            return "Ya existe un cliente registrado con ese correo electrónico.";
        if (await db.Clientes.AnyAsync(x => x.Id != c.Id && x.Telefono == c.Telefono))
            return "Ya existe un cliente registrado con ese teléfono.";
        return null;
    }

    private static async Task<ResultadoOperacion> GuardarAsync(AppelloDbContext db)
    {
        try
        {
            await db.SaveChangesAsync();
            return new(true);
        }
        catch (DbUpdateException)
        {
            // Respaldo por si dos personas guardan el mismo cliente al mismo tiempo (índices únicos)
            return new(false, "No se pudo guardar. Revisa que el correo y el teléfono no estén ya registrados.");
        }
    }
}
