using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryManagement.API.Services
{
    public interface IArticuloService
    {           
        Task<Articulo?> GetById(int Id);
        Task<IReadOnlyList<Articulo>> GetAll();
        Task<Articulo> CrearAsync(string nombre, decimal precio, int stock);
        Task CambiarNombreAsync(int id, string nombre);
        Task ActualizarPrecioAsync(int id, decimal precio);
        Task AgregarStockAsync(int id, int cantidad);
        Task RestarStockAsync(int id, int cantidad);
        Task DeleteAsync(int id);
    }
}