using Azure.Core;
using hello2.DataBase;
using hello2.DTOs.EmployeeDTOs;
using hello2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace hello2.Controllers
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeeController :ControllerBase
    {
        private readonly AppDbContext _context;

        // connexion avec base de donneés
        public EmployeeController (AppDbContext context)
        {
            _context = context;
        }

        [HttpPost] // create employee
        public IActionResult Create(CreateEmployeeDto dto)
        {
            var employe = new Employee
            {
                Name = dto.Name,
                Prenom = dto.Prenom,
                CompanyId= dto.CompanyId,
                
            };
            _context.Employees.Add(employe);
            _context.SaveChanges();
            var employeeCreated = _context.Employees
                .Include(e => e.Company)
                .FirstOrDefault(e => e.id == employe.id);

            if (employeeCreated == null)
                return NotFound("employee not found");
            var resualt = new EmployeeDto
            {
                Id = employeeCreated.id,
                Name = employeeCreated.Name,
                Prenom = employeeCreated.Prenom,
                CompanyId = employeeCreated.CompanyId,
                CompanyName = employeeCreated.Company!.Name
            };
            //var resualt = _context.Employees.Include(e => e.Company).FirstOrDefault(e => e.id == employee.id);
            return Ok(resualt);
        }

        [HttpGet] // get les employees
        public IActionResult getAll()
        {
            var employees = _context.Employees.Select(e => new EmployeeDto 
            {
                Id = e.id,
                Name = e.Name,
                Prenom = e.Prenom,
                CompanyId = e.CompanyId,
                CompanyName = e.Company!.Name,

            }).ToList();
            return Ok(employees);
        }

        [HttpDelete("{id}")] // delete employee
        public IActionResult Delete(int id)
        {
            var employee = _context.Employees.Find(id);
            if(employee == null)
            {
                return NotFound("employee n'ixist pas ");
            }
            _context.Employees.Remove(employee);
            _context.SaveChanges();

            return Ok("delete this employee avec succes");
        }

        [HttpPut("{id}")] // edit employee 
        public IActionResult update(UpdateEmployeeDto dto,int id)
        {
            var employee = _context.Employees.Include(e => e.Company).FirstOrDefault(e => e.id == id);
            if (employee == null)
                return NotFound("employee n'ixist pas ");
            if(dto.Name != null)
            employee.Name = dto.Name;
            if(dto.Prenom != null)
            employee.Prenom = dto.Prenom;
            if (dto.CompanyId != null)
                employee.CompanyId = dto.CompanyId.Value;

            _context.SaveChanges();
            var resualt = new EmployeeDto
            {
                Id = employee.id,
                Name = employee.Name,
                Prenom = employee.Prenom,
                CompanyId = employee.CompanyId,
                CompanyName = employee.Company!.Name
            };
            return Ok(resualt);
        }

    }
}
