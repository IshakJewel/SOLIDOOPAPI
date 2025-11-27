using SOLIDOOPAPI.Entities;
using SOLIDOOPAPI.Interfaces;
using SOLIDOOPAPI.Repository;

namespace SOLIDOOPAPI.Service
{
    public class ProductService
    {
        private readonly IProductInterface _repo;

        public ProductService(IProductInterface repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<Product>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Product?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task<Product> AddAsync(Product entity) => _repo.AddAsync(entity);
        public Task<bool> UpdateAsync(Product entity) => _repo.UpdateAsync(entity);
        public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
    }

}
