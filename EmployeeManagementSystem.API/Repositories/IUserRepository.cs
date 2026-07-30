using EmployeeManagementSystem.API.Models;

namespace EmployeeManagementSystem.API.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetUserByUsernameAsync(string username);
    }
}