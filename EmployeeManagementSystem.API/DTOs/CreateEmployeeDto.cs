using System.ComponentModel.DataAnnotations;
namespace EmployeeManagementSystem.API.DTOs


{
    public class CreateEmployeeDto
    {
        [Required(ErrorMessage ="Name is Required")]
        [StringLength(100,ErrorMessage ="Name shouldn't exceed 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Department is Required")]
        public string Department { get; set; }

        [Range(0,1000000,ErrorMessage ="Salary should be greater than 0")]

        public decimal Salary { get; set; }
    }
}