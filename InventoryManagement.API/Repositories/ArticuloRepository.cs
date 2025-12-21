using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryManagement.API.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Repositories
{
    public class ArticuloRepository : IArticuloRepository
    {
        private readonly AppDbContext _context;

        public ArticuloRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Articulo articulo)
        {
            await _context.AddAsync(articulo); 
        }

        public Task DeleteAsync(Articulo articulo)
        {
            _context.Articulos.Remove(articulo);
            return Task.CompletedTask;

        }

        public async Task<IReadOnlyList<Articulo>> GetAll()
        {
            var articulos = await _context.Articulos.ToListAsync();
            
            return articulos;
        }

        public async Task<Articulo?> GetById(int Id)
        {
            var articulo = await _context.Articulos.FindAsync(Id);
            return articulo;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        
    }
}