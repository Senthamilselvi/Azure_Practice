using Microsoft.EntityFrameworkCore;
using WebApplication1.Application.DTO;
using WebApplication1.Application.Interface;
using WebApplication1.Data;
using WebApplication1.Models;
namespace WebApplication1.Application.Infrastructure
{
    public class OrderRepo:IOrderRepo
    {
        private readonly AppDbContext _dbContext;
        public OrderRepo(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Order>> GetAllOrders()
        {
            var order = await _dbContext.orders.ToListAsync();
            return order;
        }
        public async Task<Order?> InsertOrders(OrderDto orderDto)
        {
            var prod=await _dbContext.products.FindAsync(orderDto.ProductId);
            if (prod == null || !prod.IsActive)
                return null;
            
            var order = new Order {
                ProductId= orderDto.ProductId,
                Quantity =orderDto.Quantity,
                TotalPrice=prod.Price *orderDto.Quantity,
                PaymentMode=orderDto.PaymentMode,
                CreatedAt=DateTime.UtcNow };
            prod.Stock-=orderDto.Quantity;
            await _dbContext.AddAsync(order);
            await _dbContext.SaveChangesAsync();
            return order;
        }
        //public async Task<Order> UpdateOrder(OrderDto orderDto)
        //{

        //    var ord = await _dbContext.orders.FirstAsync(o => o.ProductId == orderDto.ProductId);
        //    if (ord == null)
        //        return null;
        //    ord.Quantity -= orderDto.Quantity;
        //    return ord;
        //}
    }
}


