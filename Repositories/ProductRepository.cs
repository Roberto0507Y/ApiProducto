using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TiendaApi.Data;
using TiendaApi.Models;

namespace TiendaApi.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db) => _db = db;

        public async Task<IEnumerable<Product>> GetAllAsync()
            => await _db.Productos.AsNoTracking().ToListAsync();

        public async Task<Product?> GetByIdAsync(int id)
            => await _db.Productos.FindAsync(id);

        public async Task<Product> CreateAsync(Product product)
        {
            var entry = await _db.Productos.AddAsync(product);
            await _db.SaveChangesAsync();
            return entry.Entity;
        }

        public async Task<bool> UpdateAsync(Product product)
        {
            var exists = await _db.Productos.AnyAsync(p => p.Id == product.Id);
            if (!exists) return false;
            _db.Productos.Update(product);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _db.Productos.FindAsync(id);
            if (entity == null) return false;
            _db.Productos.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
