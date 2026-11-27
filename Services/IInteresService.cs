using Appello.Web.Models;

namespace Appello.Web.Services;

public interface IInteresService
{
    /// <summary>Lista los intereses con sus ClienteIntereses cargados (para contar cuántos clientes tiene cada uno).</summary>
    Task<List<Interes>> ObtenerAsync();
    Task<ResultadoOperacion> GuardarAsync(Interes interes);
    Task<ResultadoOperacion> EliminarAsync(int id);
}
