using SOLIDOOPAPI.Data;
using SOLIDOOPAPI.Entities;
using SOLIDOOPAPI.Interfaces;

namespace SOLIDOOPAPI.Repository
{
    public class ProductTypeRepository : IProductTypeRepository
    {
        private readonly AppDbContext _context;

        public ProductTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductType>> GetAllAsync()
        {
            return await _context.ProductTypes.ToListAsync();
        }

        public async Task<ProductType?> GetByIdAsync(int id)
        {
            return await _context.ProductTypes.FindAsync(id);
        }

        public async Task<ProductType> AddAsync(ProductType entity)
        {
            _context.ProductTypes.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> UpdateAsync(ProductType entity)
        {
            _context.ProductTypes.Update(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.ProductTypes.FindAsync(id);
            if (item == null) return false;

            _context.ProductTypes.Remove(item);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
