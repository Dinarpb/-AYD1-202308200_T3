namespace PideYa.Web.Models;

public class Producto
{
    public int Id { get; private set; }
    public string Nombre { get; private set; }
    public decimal Precio { get; private set; }
    public bool Activo { get; private set; }

    public Producto(int id, string nombre, decimal precio, bool activo = true)
    {
        Id = id;
        Nombre = nombre;
        Precio = precio;
        Activo = activo;
    }

    public void CambiarEstado()
    {
        Activo = !Activo;
    }
}
