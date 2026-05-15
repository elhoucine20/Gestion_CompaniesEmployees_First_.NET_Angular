using System.ComponentModel.DataAnnotations;

namespace hello2.DTOs.EmployeeDTOs
{
    public class CreateEmployeeDto
    {
        [Required]
        [MinLength(3)]
        public required string Name { get; set; }

        [Required]
        public required string Prenom { get; set; }
        
        [Required]
        public required int CompanyId { get; set; }
    }
}
