using SOLIDOOPAPI.Entities;

namespace SOLIDOOPAPI.Interfaces
{
    public interface IProductTypeRepository
    {
        Task<IEnumerable<ProductType>> GetAllAsync();
        Task<ProductType?> GetByIdAsync(int id);
        Task<ProductType> AddAsync(ProductType entity);
        Task<bool> UpdateAsync(ProductType entity);
        Task<bool> DeleteAsync(int id);
    }
}
