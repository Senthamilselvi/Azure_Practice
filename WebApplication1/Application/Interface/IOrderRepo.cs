using WebApplication1.Models;
using WebApplication1.Application.DTO;

namespace WebApplication1.Application.Interface
{
    public interface IOrderRepo
    {
        Task<IEnumerable<Order>> GetAllOrders();
        Task<Order> InsertOrders(OrderDto orderDto);
       // Task<Order> UpdateOrder(OrderDto orderDto);
    }
}
