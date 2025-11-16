using MyWebAPI.Models;
using MyWebAPI.Repositories;

namespace MyWebAPI.Services
{

    public class ProductService : IProductService
    {

        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo=repo;

        }



        public Task<Product> AddAsync(Product product)=>_repo.AddAsync(product);


        public Task<bool> DeleteAsync(int id)=>_repo.DeleteAsync(id);

        public Task<IEnumerable<Product>> GetAllAsync()=>_repo.GetAllAsync();

        public Task<Product?> GetByIdAsync(int id)=>_repo.GetByIdAsync(id);

        public Task<Product?> UpdateAsync(Product product)=>_repo.UpdateAsync(product);
    }
}