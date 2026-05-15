using System.ComponentModel.DataAnnotations;

namespace hello2.DTOs.EmployeeDTOs
{
    public class UpdateEmployeeDto
    {
        [MinLength(3)]
        public string? Name { get; set; }

        [MinLength(3)]
        public string? Prenom { get; set; }

        public int? CompanyId { get; set; }
    }
}
