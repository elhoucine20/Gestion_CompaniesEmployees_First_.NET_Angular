namespace hello2.Models
{
    public class Employee
    {
        public int id { get; set; }
        public required string Name { get; set; }
        public required string Prenom { get; set; }
        public int CompanyId { get; set; }
        public  Company? Company { get; set; } 
        public List<BankAccount> BankAccounts { get; set; } = new();
    }
}
