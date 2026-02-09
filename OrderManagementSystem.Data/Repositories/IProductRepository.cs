using OrderManagementSystem.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrderManagementSystem.Data.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<Product> GetByCodeAsync(string code);
        Task<IEnumerable<Product>> GetByCategoryAsync(string category);
        Task<IEnumerable<Product>> GetProductsWithOrderItemsAsync();
    }
}