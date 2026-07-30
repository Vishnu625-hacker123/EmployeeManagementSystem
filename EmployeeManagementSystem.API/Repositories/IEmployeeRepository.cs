using EmployeeManagementSystem.API.Models;

namespace EmployeeManagementSystem.API.Repositories
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetEmployees();
        Task<Employee?> GetEmployee(int id);
        Task AddEmployee(Employee employee);
        Task<bool> UpdateEmployee(int id, Employee employee);
        Task<bool> DeleteEmployee(int id);
    }
}