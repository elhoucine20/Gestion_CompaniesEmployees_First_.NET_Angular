using System.ComponentModel.DataAnnotations;

namespace hello2.DTOs.BankAccountDTOs
{
    public class BankAccountDto
    {
        public int Id {  get; set; }
        public string RIB{ get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;

        public int? EmployeeId { get; set; }
        public int? CompanyId { get; set; }
    }
}
