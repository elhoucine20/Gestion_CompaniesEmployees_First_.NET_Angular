using System.ComponentModel.DataAnnotations;

namespace hello2.DTOs.BankAccountDTOs
{
    public class UpdateBankAccountDto
    {
        [StringLength(24, MinimumLength = 24)]
        [RegularExpression(@"^\d{24}$")]
        public string? RIB { get; set; }

        [MinLength(3)]
        [MaxLength(50)]
        public string? BankName { get; set; }

        public int? EmployeeId { get; set; }

        public int? CompanyId { get; set; }
    }
}
