using AutoMapper;
using EmployeeManagementSystem.API.DTOs;
using EmployeeManagementSystem.API.Models;
using EmployeeManagementSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.API.Controllers
{
    [ApiController]
    [Route("employees")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        private readonly IMapper _mapper;

        public EmployeeController(IEmployeeService employeeService,IMapper mapper)
        {
            _employeeService = employeeService;
            _mapper = mapper;
        }

        // GET: /employees
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {

            var employees = await _employeeService.GetEmployees();
            var employeeDto = employees.Select(employee => new EmployeeDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Department = employee.Department,
            }).ToList();
            return Ok(employeeDto);
        }

        // GET: /employees/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployee(int id)
        {
            var employee = await _employeeService.GetEmployee(id);

            if (employee == null)
                return NotFound();
            //var employeedto = new EmployeeDto()
            //{
            //    Id = employee.Id,
            //    Name = employee.Name,
            //    Department = employee.Department

            //};
            var employeedto = _mapper.Map<EmployeeDto>(employee);

            return Ok(employeedto);
        }

        // POST: /employees
        
        [HttpPost]
        public async Task<IActionResult> AddEmployee(CreateEmployeeDto dto)
        
        {
            var employee = _mapper.Map<Employee>(dto);//(

            await _employeeService.AddEmployee(employee);

          var employeeDto = _mapper.Map<EmployeeDto>(employee);//Saving in DB[(employee) should be saved)

            return CreatedAtAction(
                nameof(GetEmployee),
                new { id = employeeDto.Id},
                employeeDto    
            );
        }

        // PUT: /employees/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeDto dto)
        {
            var employee = _mapper.Map<Employee>(dto);
            bool isUpdated = await _employeeService.UpdateEmployee(id, employee);

            if (!isUpdated)
                return NotFound();

            return NoContent();
        }

        // DELETE: /employees/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {

            bool isDeleted = await _employeeService.DeleteEmployee(id);

            if (!isDeleted)
                return NotFound();

            return NoContent();
        }
    }
}