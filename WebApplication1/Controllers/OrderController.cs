using Microsoft.AspNetCore.Mvc;
using WebApplication1.Application.DTO;
using WebApplication1.Application.Interface;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {

        private readonly IOrderRepo _repo;
        public OrderController(IOrderRepo repo)
        {
            _repo = repo;
        }
        [HttpGet("AllOrders")]
        public async Task<ActionResult<IEnumerable<Order>>> GetAllOrders()
        {
            var order = await _repo.GetAllOrders();
            return Ok(order);
        }
        [HttpPost("InsertOrders")]
        public async Task<ActionResult<Order>> InsertOrders([FromBody] OrderDto orderDto)
        { 
        var order= await _repo.InsertOrders(orderDto);
            return Ok(order);
        }
        //[HttpPut("UpdateOrders")]
        //public async Task<ActionResult<Order>> UpdateOrder([FromBody] OrderDto orderDto)
        //{ 
        //var order = await _repo.UpdateOrder(orderDto);
        //    return Ok(order);
       // }
    }
}
