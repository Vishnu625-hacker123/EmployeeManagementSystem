using EmployeeManagementSystem.API.Data;
using EmployeeManagementSystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.API.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly EmployeeDbContext _context;

        public UserRepository(EmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
        }
    }
}