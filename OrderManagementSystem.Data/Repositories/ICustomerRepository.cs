using OrderManagementSystem.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrderManagementSystem.Data.Repositories
{
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        Task<Customer> GetCustomerWithOrdersAsync(Guid customerId);
        Task<Customer> GetByCodeAsync(string code);
    }
}