using System.ComponentModel.DataAnnotations;

namespace hello2.DTOs.EmployeeDTOs
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public int  CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
    }
}
