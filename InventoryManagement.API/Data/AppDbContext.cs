using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace InventoryManagement.API.Data
{
    public class AppDbContext : DbContext 
    {
        public DbSet<Articulo> Articulos { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        
    }
}