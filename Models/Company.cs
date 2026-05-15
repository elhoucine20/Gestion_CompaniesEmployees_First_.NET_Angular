using Microsoft.EntityFrameworkCore;

namespace hello2.Models
{
    [Index(nameof(Email),IsUnique =true)]
    public class Company
    {
        public int id { get; set; }
        public required string Name {  get; set; }
        public required string City { get; set; }
        public required string Address { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }
        public List<Employee> Employees { get; set; } = new();
        public List<BankAccount> BankAccounts { get; set; } = new();

    }
}
