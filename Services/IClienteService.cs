using Appello.Web.Models;

namespace Appello.Web.Services;

public interface IClienteService
{
    /// <summary>Lista clientes; todos los filtros son opcionales y se combinan.</summary>
    Task<List<Cliente>> ObtenerAsync(string? busqueda, int? tipoClienteId, int? interesId);
    Task<Cliente?> ObtenerPorIdAsync(int id);
    Task<ResultadoOperacion> CrearAsync(Cliente cliente, IEnumerable<int> interesIds);
    Task<ResultadoOperacion> ActualizarAsync(Cliente cliente, IEnumerable<int> interesIds);
    Task<ResultadoOperacion> EliminarAsync(int id);

    /// <summary>Panel del administrador.</summary>
    Task<ResumenClientes> ObtenerResumenAsync();

    /// <summary>Autoservicio del cliente: nombre, teléfono e intereses de su propia cuenta.</summary>
    Task<ResultadoOperacion> ActualizarPerfilAsync(int clienteId, string nombre, string telefono, IEnumerable<int> interesIds);

    // Catálogos para los formularios y filtros
    Task<List<TipoCliente>> ObtenerTiposAsync();
    Task<List<Interes>> ObtenerInteresesAsync();
    Task<List<Usuario>> ObtenerVendedoresAsync();
}
