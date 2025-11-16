using Microsoft.EntityFrameworkCore;
using MyWebAPI.Data;
using MyWebAPI.Models;

namespace MyWebAPI.Repositories
{

    public class ProductRepository : IProductRepository
    {

        private readonly AppDbContext _context;


        public ProductRepository(AppDbContext context)
        {
            _context=context;
            
        }


        public async Task<Product> AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }



        public async Task<bool> DeleteAsync(int id)
        {
            var p=await _context.Products.FindAsync(id);
            if(p==null) return false;

            _context.Products.Remove(p);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<IEnumerable<Product>> GetAllAsync()
        =>await _context.Products.ToListAsync();

        public async Task<Product?> GetByIdAsync(int id)
        =>await _context.Products.FindAsync(id);


        public async Task<Product?> UpdateAsync(Product product)
        {
            var existing = await _context.Products.FindAsync(product.Id);
            if (existing == null) return null;

            existing.Name = product.Name;
            existing.Price = product.Price;
            await _context.SaveChangesAsync();

            return existing;
        }
    }
}