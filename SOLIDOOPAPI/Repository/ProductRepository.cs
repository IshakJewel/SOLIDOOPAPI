using Microsoft.EntityFrameworkCore;
using SOLIDOOPAPI.Data;
using SOLIDOOPAPI.Entities;
using SOLIDOOPAPI.Interfaces;

namespace SOLIDOOPAPI.Repository
{
    public class ProductRepository : IProductInterface
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(x => x.ProductType)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(x => x.ProductType)
                .FirstOrDefaultAsync(x => x.ProductId == id);
        }

        public async Task<Product> AddAsync(Product entity)
        {
            _context.Products.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> UpdateAsync(Product entity)
        {
            _context.Products.Update(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.Products.FindAsync(id);
            if (item == null) return false;

            _context.Products.Remove(item);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
