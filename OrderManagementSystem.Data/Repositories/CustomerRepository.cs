using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data.Entities;
using System;
using System.Threading.Tasks;

namespace OrderManagementSystem.Data.Repositories
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Customer> GetCustomerWithOrdersAsync(Guid customerId)
        {
            return await _context.Customers
                .Include(c => c.Orders)
                .FirstOrDefaultAsync(c => c.Id == customerId);
        }

        public async Task<Customer> GetByCodeAsync(string code)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.Code == code);
        }
    }
}