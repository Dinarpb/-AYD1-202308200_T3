using Microsoft.AspNetCore.Mvc;
using PideYa.Web.Models;
using PideYa.Web.Services;

namespace PideYa.Web.Controllers;

public class MenuController(IProductoService productos) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var vm = productos.ObtenerActivos()
            .Select(p => new ProductoMenuVm
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Precio = p.Precio
            })
            .ToList();

        return View(vm);
    }
}
