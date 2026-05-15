using System.ComponentModel.DataAnnotations;

namespace hello2.DTOs.CompanyDTOs
{
    public class UpdateCompanyDto
    {
        [Required]
        [MinLength(3)]
        [MaxLength(20)]
        public string ? Name { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(20)]
        public string ? City { get; set; }

        [Required]
        [MinLength(4)]
        [MaxLength(60)]
        public string ? Address { get; set; }

        [Required]
        [EmailAddress]
        public string ? Email { get; set; }

        [Phone]
        [MinLength(10)]
        [MaxLength(15)]
        public string ? Phone { get; set; }
    }
}
