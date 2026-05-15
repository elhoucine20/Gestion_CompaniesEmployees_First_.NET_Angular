using Microsoft.EntityFrameworkCore;

namespace hello2.Models

{
    [Index(nameof(RIB),IsUnique = true)]
    public class BankAccount
    {
        public int id { get; set; }
        public required string RIB { get; set; }
        public required string BankName { get; set; }
        public int ? EmployeeId { get; set; } // nullable
        public Employee ? Employee { get; set; }
        public int ? CompanyId { get; set; } // nullable
        public Company ? Company { get; set; }
    }
}
