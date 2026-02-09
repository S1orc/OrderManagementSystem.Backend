using OrderManagementSystem.Data.Entities;
using OrderManagementSystem.Data.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrderManagementSystem.Data.Repositories
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<Order> GetOrderWithDetailsAsync(Guid id);
        Task<IEnumerable<Order>> GetOrdersByCustomerWithDetailsAsync(Guid customerId);
        Task<IEnumerable<Order>> GetOrdersByStatusWithDetailsAsync(OrderStatus status);
        Task<Order> GetOrderByNumberWithDetailsAsync(int orderNumber);
    }
}