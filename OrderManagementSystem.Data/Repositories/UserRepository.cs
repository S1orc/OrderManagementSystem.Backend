using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data.Entities;
using System;
using System.Threading.Tasks;

namespace OrderManagementSystem.Data.Repositories
{
    public class UserRepository : GenericRepository<AppUser>, IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<AppUser> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<AppUser> GetUserWithCustomerAsync(Guid userId)
        {
            return await _context.Users
                .Include(u => u.Customer)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }
    }
}