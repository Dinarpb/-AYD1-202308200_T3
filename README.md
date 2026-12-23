# PideYa.Web — Tarea 3 (HU-04)

Aplicación web ASP.NET Core MVC (.NET 10) para activar o desactivar productos del menú en memoria y mostrar únicamente los productos activos al estudiante.

## Cómo ejecutar

1. Tener instalado el SDK de **.NET 10**.
2. Abrir una terminal dentro de la carpeta `PideYa.Web/`.
3. Ejecutar:

```bash
dotnet run
```

4. Abrir en el navegador la dirección que indique la terminal (por defecto `http://localhost:5080`):
   - `GET /MenuAdmin` — Administración de menú (todos los productos con estado y botón por fila).
   - `POST /MenuAdmin/CambiarEstado/{id}` — Activa o desactiva un producto y redirige a `/MenuAdmin`.
   - `GET /Menu` — Menú del estudiante (solo productos activos).

## Trazabilidad (HU → acción → vista)

| HU | Ruta y verbo HTTP | Controlador y acción (C) | Modelo / Servicio (M) | Vista Razor (V) |
| --- | --- | --- | --- | --- |
| HU-04: Listar todos los productos con su estado | `GET /MenuAdmin` | `MenuAdminController.Index()` | `IProductoService.ObtenerTodos()` → `Producto` → `ProductoAdminVm` | `Views/MenuAdmin/Index.cshtml` |
| HU-04: Activar o desactivar un producto | `POST /MenuAdmin/CambiarEstado/{id}` | `MenuAdminController.CambiarEstado(int id)` | `IProductoService.CambiarEstado(id)` → `Producto.CambiarEstado()` | Redirige (PRG) a `Views/MenuAdmin/Index.cshtml` |
| HU-04: Mostrar solo productos activos al estudiante | `GET /Menu` | `MenuController.Index()` | `IProductoService.ObtenerActivos()` → `Producto` → `ProductoMenuVm` | `Views/Menu/Index.cshtml` |

## Estructura MVC

- `Models/`: Entidad `Producto` (con `CambiarEstado()` y setters privados) y ViewModels `ProductoAdminVm` / `ProductoMenuVm`.
- `Services/`: Contrato `IProductoService` e implementación en memoria `ProductoServiceEnMemoria` (registrada como `Singleton` en `Program.cs`).
- `Controllers/`: `MenuAdminController`, `MenuController` y `HomeController`.
- `Views/`: Vistas Razor tipadas sin lógica de negocio ni consultas.
