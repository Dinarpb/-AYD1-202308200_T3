using PideYa.Web.Models;

namespace PideYa.Web.Services;

public interface IProductoService
{
    IReadOnlyList<Producto> ObtenerTodos();
    IReadOnlyList<Producto> ObtenerActivos();
    bool CambiarEstado(int id);
}
