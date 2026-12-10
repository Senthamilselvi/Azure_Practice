using WebApplication1.Models;
using WebApplication1.Application.DTO;

namespace WebApplication1.Application.Interface
{
    public interface IProductRepo
    {
        Task<IEnumerable<Product>> GetAllProducts();
        Task<Product> GetProductById(int id);
        Task<Product> AddProduct(ProductDto product);
        Task<int> UpdateProduct(Product product);
        Task<bool> DeleteProduct(int id);
   //     Task<Product> SearchProducts(int id, string KeySet);
    }
}
