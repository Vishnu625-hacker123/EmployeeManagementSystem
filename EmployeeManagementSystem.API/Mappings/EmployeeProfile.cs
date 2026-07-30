using AutoMapper;
using EmployeeManagementSystem.API.DTOs;
using EmployeeManagementSystem.API.Models;

namespace EmployeeManagementSystem.API.Mappings
{
    public class EmployeeProfile : Profile
    {
        public EmployeeProfile()
        {
            CreateMap<Employee, EmployeeDto>();

            CreateMap<CreateEmployeeDto, Employee>();

            CreateMap<UpdateEmployeeDto, Employee>();
        }
    }
}