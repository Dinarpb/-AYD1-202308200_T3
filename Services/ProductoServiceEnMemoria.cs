using System.Threading;
using PideYa.Web.Models;

namespace PideYa.Web.Services;

public class ProductoServiceEnMemoria : IProductoService
{
    private readonly Lock _lock = new();
    private readonly List<Producto> _productos =
    [
        new Producto(1, "Café americano", 12.00m, true),
        new Producto(2, "Tostada con aguacate", 20.00m, true),
        new Producto(3, "Sándwich de pollo", 28.00m, true),
        new Producto(4, "Jugo de naranja", 15.00m, false),
        new Producto(5, "Pastel de chocolate", 22.00m, true)
    ];

    public IReadOnlyList<Producto> ObtenerTodos()
    {
        lock (_lock)
        {
            return _productos.ToList();
        }
    }

    public IReadOnlyList<Producto> ObtenerActivos()
    {
        lock (_lock)
        {
            return _productos.Where(p => p.Activo).ToList();
        }
    }

    public bool CambiarEstado(int id)
    {
        lock (_lock)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id);
            if (producto is null)
                return false;

            producto.CambiarEstado();
            return true;
        }
    }
}
