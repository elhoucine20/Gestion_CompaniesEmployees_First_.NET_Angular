using hello2.DataBase;
using hello2.DTOs.BankAccountDTOs;
using hello2.Models;
using Microsoft.AspNetCore.Mvc;

namespace hello2.Controllers
{
    [ApiController]
    [Route("api/bankAccounts")]
    public class BankAccountController: ControllerBase
    {
        private readonly AppDbContext _context;
        public BankAccountController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult getAccounts()
        {
            var accounts = _context.BankAccounts.Select(ac => new BankAccountDto
            {
                Id = ac.id,
                RIB = ac.RIB,
                BankName = ac.BankName,
                EmployeeId = ac.EmployeeId,
                CompanyId = ac.CompanyId
            }).ToList();
            return Ok(accounts);
        }

        [HttpPost]
        public IActionResult AddAccount(CreateBankAccountDto dto) {
            if ((dto.CompanyId == null && dto.EmployeeId == null) ||
                (dto.CompanyId != null && dto.EmployeeId != null))
                return BadRequest("bank account  belong to employee or compnay ");

          var bankAccount = new BankAccount {
             BankName = dto.BankName,
             RIB = dto.RIB,
             CompanyId = dto.CompanyId,
             EmployeeId = dto.EmployeeId,
          };
            _context.BankAccounts.Add(bankAccount);
            _context.SaveChanges();
            var result = new BankAccountDto
            {
                Id = bankAccount.id,
                RIB = bankAccount.RIB,
                BankName = bankAccount.BankName,
                EmployeeId = bankAccount.EmployeeId,
                CompanyId = bankAccount.CompanyId
            };

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteAccount(int id)
        {
            var account = _context.BankAccounts.Find(id);
            if (account == null)
                return NotFound("ce account n'ixist pas ");

            _context.BankAccounts.Remove(account);
            _context.SaveChanges();
            //return NoContent();
            return Ok("deleted avec success");
        }
    }
}
