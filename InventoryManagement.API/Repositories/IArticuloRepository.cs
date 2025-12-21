using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryManagement.API.Repositories
{
    public interface IArticuloRepository
    {
        Task<Articulo?> GetById(int Id);
        Task<IReadOnlyList<Articulo>> GetAll();
        Task AddAsync(Articulo articulo);
        Task DeleteAsync(Articulo articulo);
        Task SaveChangesAsync();
    }
}
