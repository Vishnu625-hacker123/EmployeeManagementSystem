using EmployeeManagementSystem.API.Models;

namespace EmployeeManagementSystem.API.Services
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetEmployees();

        Task<Employee?> GetEmployee(int id);

        Task AddEmployee(Employee employee);

        Task<bool> UpdateEmployee(int id, Employee updatedEmployee);

        Task<bool> DeleteEmployee(int id);
    }
}