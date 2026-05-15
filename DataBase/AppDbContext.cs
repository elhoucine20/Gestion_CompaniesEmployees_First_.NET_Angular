using Microsoft.EntityFrameworkCore;
using hello2.Models;

namespace hello2.DataBase;

// class que va communique avec la  base de donneés
public class AppDbContext : DbContext //manager de database 
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    //DbSet => i wnat table que s'appelle Users en model User 
    public DbSet<User> Users { get; set; } 
    public DbSet<Company> Companies { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<BankAccount> BankAccounts { get; set; }
}