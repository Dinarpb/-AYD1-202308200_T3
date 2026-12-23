using Microsoft.AspNetCore.Mvc;
using PideYa.Web.Models;
using PideYa.Web.Services;

namespace PideYa.Web.Controllers;

public class MenuAdminController(IProductoService productos) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var vm = productos.ObtenerTodos()
            .Select(p => new ProductoAdminVm
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Precio = p.Precio,
                Activo = p.Activo
            })
            .ToList();

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id)
    {
        if (!productos.CambiarEstado(id))
            return NotFound();

        return RedirectToAction(nameof(Index));
    }
}
