namespace PideYa.Web.Models;

public class ProductoAdminVm
{
    public int Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public decimal Precio { get; init; }
    public bool Activo { get; init; }
}

public class ProductoMenuVm
{
    public int Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public decimal Precio { get; init; }
}
