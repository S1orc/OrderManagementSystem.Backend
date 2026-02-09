using OrderManagementSystem.Data.Entities;
using System.Threading.Tasks;

namespace OrderManagementSystem.Data.Repositories
{
    public interface IUserRepository : IGenericRepository<AppUser>
    {
        Task<AppUser> GetByEmailAsync(string email);
        Task<AppUser> GetUserWithCustomerAsync(Guid userId);
    }
}