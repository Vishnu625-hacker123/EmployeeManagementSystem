namespace EmployeeManagementSystem.API.Services
{
    public interface IJwtTokenService
    {
        string GenerateToken(string username, string role);
    }
}