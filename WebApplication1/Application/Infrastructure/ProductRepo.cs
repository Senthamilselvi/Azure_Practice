using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Application.DTO;
using WebApplication1.Application.Interface;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Application.Infrastructure
{

    public class ProductRepo:IProductRepo
    {
        private readonly AppDbContext _dbContext;
        public ProductRepo(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
 
        public async Task<IEnumerable<Product>> GetAllProducts()
        {
            var prod = await _dbContext.products.ToListAsync();
            return prod;
        }
        public async Task<Product> GetProductById(int id)
        {
            var prod = await _dbContext.products.FindAsync(id);
            return prod;

        }
        public async Task<Product> AddProduct(ProductDto productDto)
        {
           var prod= (new Product
            {
            Name=productDto.Name,
            Price=productDto.Price,
            Stock=productDto.Stock,
            IsActive=productDto.IsActive});
            await _dbContext.products.AddAsync(prod);
            await _dbContext.SaveChangesAsync();
            return prod; 
        }
       public async Task<int> UpdateProduct(Product product)
        {

            return await _dbContext.products
             .Where(p => p.Id == product.Id)
             .ExecuteUpdateAsync(s => s.SetProperty(p => p.Name, product.Name)
             .SetProperty(p => p.Price, product.Price)
             .SetProperty(p => p.Stock, product.Stock)
             .SetProperty(p => p.IsActive, product.IsActive));
               
        }
       public async Task<bool> DeleteProduct(int id)
        {
            var prod = await _dbContext.products.FindAsync(id);
            if (prod == null)
                return false;

            _dbContext.products.Remove(prod);
            await _dbContext.SaveChangesAsync();            
            return true;
        }
        //public Task<Product> SearchProducts(int id, string KeySet)
        //{
        //    var prod= 

        //}
    }
}
