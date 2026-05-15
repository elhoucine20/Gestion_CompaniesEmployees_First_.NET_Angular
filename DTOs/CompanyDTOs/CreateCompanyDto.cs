using System.ComponentModel.DataAnnotations;

namespace hello2.DTOs.CompanyDTOs
{
    public class CreateCompanyDto
    {
        [Required]
        [MinLength(3)]
        [MaxLength(20)]
        public required string Name { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(20)]
        public required string City { get; set; }

        [Required]
        [MinLength(4)]
        [MaxLength(60)]
        public required string Address { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Phone]
        [MinLength(10)]
        [MaxLength(15)]
        public required string Phone { get; set; } = string.Empty;
    }
}
