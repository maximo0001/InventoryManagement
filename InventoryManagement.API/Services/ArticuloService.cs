using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using InventoryManagement.API.Repositories;

namespace InventoryManagement.API.Services
{
    public class ArticuloService : IArticuloService
    {
        private readonly IArticuloRepository _repo;

        public ArticuloService (IArticuloRepository repo)
        {
            _repo = repo;
        }

        public async Task ActualizarPrecioAsync(int id, decimal precio)
        {
            var articulo = await _repo.GetById(id);
            if (articulo is null)
                throw new KeyNotFoundException("Artículo no encontrado");
                
            articulo.ActualizarPrecio(precio);

            await _repo.SaveChangesAsync();
        }

        public async Task AgregarStockAsync(int id, int cantidad)
        {
            var articulo = await _repo.GetById(id);
            
            if(articulo is null)
                throw new KeyNotFoundException("Artículo no encontrado");

            articulo.AgregarStock(cantidad);
            
            await _repo.SaveChangesAsync();
        }

        public async Task CambiarNombreAsync(int id, string nombre)
        {
            var articulo = await _repo.GetById(id);
            
            if(articulo is null)
                throw new KeyNotFoundException("Artículo no encontrado");

            articulo.CambiarNombre(nombre);
            
            await _repo.SaveChangesAsync();
        }

        public async Task<Articulo> CrearAsync(string nombre, decimal precio, int stock)
        {
            var articulo = new Articulo(nombre, precio, stock);

            await _repo.AddAsync(articulo);
            await _repo.SaveChangesAsync();
            
            return articulo;
        }

        public async Task DeleteAsync(int id)
        {
            var articulo = await _repo.GetById(id);

            if(articulo is null)
                throw new KeyNotFoundException("Artículo no encontrado");
            
            await _repo.DeleteAsync(articulo);
            await _repo.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<Articulo>> GetAll()
        {
            var articulos = await _repo.GetAll();
            return articulos;
        }

        public async Task<Articulo?> GetById(int Id)
        {
            var articulo = await _repo.GetById(Id);
            
            if (articulo is null)
                throw new KeyNotFoundException("Artículo no encontrado");
            
            return articulo;
        }

        public async Task RestarStockAsync(int id, int cantidad)
        {
            var articulo = await _repo.GetById(id);
            if (articulo is null) 
                throw new KeyNotFoundException("Articulo no encontrado"): 

            articulo.RestarStock(cantidad);

            await _repo.SaveChangesAsync();
        }
    }
}