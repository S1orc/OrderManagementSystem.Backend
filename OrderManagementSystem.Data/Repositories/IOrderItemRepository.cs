using OrderManagementSystem.Data.Entities;

namespace OrderManagementSystem.Data.Repositories
{
    public interface IOrderItemRepository : IGenericRepository<OrderItem>
    {
        Task<IEnumerable<OrderItem>> GetOrderItemsWithProductAsync(Guid orderId);
        Task<IEnumerable<OrderItem>> GetByOrderIdAsync(Guid orderId);
    }
}