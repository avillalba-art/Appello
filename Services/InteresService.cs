using Appello.Web.Data;
using Appello.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Appello.Web.Services;

public class InteresService : IInteresService
{
    private readonly IDbContextFactory<AppelloDbContext> _factory;

    public InteresService(IDbContextFactory<AppelloDbContext> factory) => _factory = factory;

    public async Task<List<Interes>> ObtenerAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Intereses.AsNoTracking()
            .Include(i => i.ClienteIntereses)
            .OrderBy(i => i.Nombre)
            .ToListAsync();
    }

    /// <summary>Crea el interés si Id = 0; si no, lo actualiza.</summary>
    public async Task<ResultadoOperacion> GuardarAsync(Interes interes)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var nombre = interes.Nombre.Trim();

        if (await db.Intereses.AnyAsync(i => i.Id != interes.Id && i.Nombre == nombre))
            return new(false, "Ya existe un interés con ese nombre.");

        if (interes.Id == 0)
        {
            db.Intereses.Add(new Interes { Nombre = nombre });
        }
        else
        {
            var existente = await db.Intereses.FindAsync(interes.Id);
            if (existente is null) return new(false, "El interés ya no existe.");
            existente.Nombre = nombre;
        }

        await db.SaveChangesAsync();
        return new(true);
    }

    public async Task<ResultadoOperacion> EliminarAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var interes = await db.Intereses.FindAsync(id);
        if (interes is null) return new(false, "El interés ya no existe.");

        // No se elimina si hay clientes que lo tienen asignado
        if (await db.ClienteIntereses.AnyAsync(ci => ci.InteresId == id))
            return new(false, "No se puede eliminar: hay clientes con este interés. Quítalo de sus fichas primero.");

        db.Intereses.Remove(interes);
        await db.SaveChangesAsync();
        return new(true);
    }
}
