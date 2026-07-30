using EmployeeManagementSystem.API.Models;

namespace EmployeeManagementSystem.API.Services
{
    public interface IUserService
    {
        Task<User?> AuthenticateAsync(string username, string password);
    }
}