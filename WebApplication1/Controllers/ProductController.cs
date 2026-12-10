using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Application.DTO;
using WebApplication1.Application.Interface;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepo _repo;

        public ProductController(IProductRepo repo)
        {
            _repo = repo;
        }
        [HttpGet("GetAllProduct")]
        public async Task<ActionResult<IEnumerable<Product>>> GetAllProducts()
        {
            var product = await _repo.GetAllProducts();
            return Ok(product);
        }
        [HttpGet("GetByProduct")]
        public async Task<ActionResult<Product>> GetProductById(int id)
        { 
        var product = await _repo.GetProductById(id);
            return Ok(product);
        }
        [HttpPost("AddProducts")]
        public async Task<ActionResult<Product>> AddProduct([FromBody] ProductDto product)
        {
            var prod = await _repo.AddProduct(product);
            return Ok(prod);
        }
        [HttpPut("UpdateProducts")]
       public async Task<ActionResult<Product>> UpdateProduct(Product product)
         {
        int row = await _repo.UpdateProduct(product);
            if(row==0)
            {
                return NotFound();
            }
            var prod = await _repo.GetProductById(product.Id);
            return Ok(prod);
          
        }
        [HttpDelete("DeleteProducts")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var deleted = await _repo.DeleteProduct(id);
            if (!deleted)
            { 
                return NotFound();
        }
            return NoContent();
            
        }
    }
}
