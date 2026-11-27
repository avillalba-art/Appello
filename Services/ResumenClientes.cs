using Appello.Web.Models;

namespace Appello.Web.Services;

public record ConteoItem(string Nombre, int Cantidad);

public record ResumenClientes(
    int Total,
    List<ConteoItem> PorTipo,
    List<ConteoItem> PorInteres,
    List<Cliente> Recientes);
