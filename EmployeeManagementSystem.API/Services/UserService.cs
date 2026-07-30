using EmployeeManagementSystem.API.Models;
using EmployeeManagementSystem.API.Repositories;

namespace EmployeeManagementSystem.API.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            var user = await _userRepository.GetUserByUsernameAsync(username);

            if (user == null)
                return null;

            if (user.Password != password)
                return null;

            return user;
        }
    }
}