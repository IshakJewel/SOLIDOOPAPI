using SOLIDOOPAPI.Entities;

namespace SOLIDOOPAPI.Interfaces
{
    public interface IProductInterface
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product> AddAsync(Product entity);
        Task<bool> UpdateAsync(Product entity);
        Task<bool> DeleteAsync(int id);

    }
}
