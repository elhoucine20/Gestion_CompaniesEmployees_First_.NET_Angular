using hello2.Models;
using System.ComponentModel.DataAnnotations;

namespace hello2.DTOs.CompanyDTOs
{
    public class CompanyDto
    {
        public  int      Id      { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(20)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MinLength(3)]
        [MaxLength(20)]
        public  string   City    { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public  string   Email   { get; set; } = string.Empty;

        [Required]
        [MinLength(4)]
        [MaxLength(60)]
        public  string   Address { get; set; } = string.Empty;

        [Phone]
        [MinLength(10)]
        [MaxLength(15)]
        public string? Phone { get; set; } 
    }
}
