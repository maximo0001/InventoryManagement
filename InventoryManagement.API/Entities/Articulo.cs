namespace InventoryManagement.API;

public class Articulo
{
    public int Id {get; private set;}
    public string Nombre {get; private set;}
    public decimal Precio {get; private set;}
    public int Stock {get; private set;}

    public Articulo(string nombre, decimal precio, int stock)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("Nombre requerido.",nameof(nombre));
        
        if (precio <= 0)
            throw new ArgumentException("Precio inválido.");
        
        if (stock < 0)
            throw new ArgumentException("Stock inválido.");

        Nombre = nombre;
        Precio = precio;
        Stock = stock;
    }
    public void CambiarNombre(string nuevoNombre)
    {
        if (string.IsNullOrWhiteSpace(nuevoNombre))
            throw new ArgumentException("Nombre requerido.",nameof(nuevoNombre));
        
        Nombre = nuevoNombre;
    }
    public void ActualizarPrecio(decimal nuevoPrecio)
    {
        if (nuevoPrecio <= 0)
            throw new ArgumentException("Precio inválido.");
        
        Precio = nuevoPrecio;
    }

    public void AgregarStock(int cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentException("Esta función solo recibe valores positivos.");

        Stock += cantidad;
    }

    public void RestarStock (int cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentException("Esta función solo recibe valores positivos.");

        if (Stock - cantidad < 0)
            throw new InvalidOperationException("No hay stock suficiente.");
        
        Stock -= cantidad;
    }
}
