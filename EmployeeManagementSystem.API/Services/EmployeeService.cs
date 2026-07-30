using EmployeeManagementSystem.API.Models;
using EmployeeManagementSystem.API.Repositories;

namespace EmployeeManagementSystem.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<List<Employee>> GetEmployees()
        {
            return await _employeeRepository.GetEmployees();
        }

        public async Task<Employee?> GetEmployee(int id)
        {
            return await _employeeRepository.GetEmployee(id);
        }

        public async Task AddEmployee(Employee employee)
        {
            await _employeeRepository.AddEmployee(employee);
        }

        public async Task<bool> UpdateEmployee(int id, Employee updatedEmployee)
        {
            return await _employeeRepository.UpdateEmployee(id, updatedEmployee);
        }

        public async Task<bool> DeleteEmployee(int id)
        {
            return await _employeeRepository.DeleteEmployee(id);
        }
    }
}