using System.ComponentModel.DataAnnotations;

namespace hello2.DTOs.BankAccountDTOs
{
    public class CreateBankAccountDto
    {
        [Required]
        [StringLength(24,MinimumLength =24, ErrorMessage = "RIB doit contient exactement 24  chifres")]
        [RegularExpression(@"^\d{24}$", ErrorMessage = "RIB doit contient uniquement des chifres")]
        public string RIB { get; set; } = string.Empty;

        [Required]
        [MinLength(3)]
        [MaxLength(50)]
        public string BankName { get; set; } = string.Empty;

        public int? EmployeeId { get; set; }
        public int? CompanyId { get; set; }

    }
}
