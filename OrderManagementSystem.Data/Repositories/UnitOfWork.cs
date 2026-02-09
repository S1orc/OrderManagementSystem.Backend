using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data.Entities;

namespace OrderManagementSystem.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        private ICustomerRepository _customers;
        private IProductRepository _products;
        private IOrderRepository _orders;
        private IOrderItemRepository _orderItems;
        private IUserRepository _users;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public ICustomerRepository Customers
            => _customers ??= new CustomerRepository(_context);

        public IProductRepository Products
            => _products ??= new ProductRepository(_context);

        public IOrderRepository Orders
            => _orders ??= new OrderRepository(_context);

        public IOrderItemRepository OrderItems 
            => _orderItems ??= new OrderItemRepository(_context);

        public IUserRepository Users
            => _users ??= new UserRepository(_context);

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }
}