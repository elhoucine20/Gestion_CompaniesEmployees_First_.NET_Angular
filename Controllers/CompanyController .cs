using Azure.Core;
using hello2.DataBase;
using hello2.DTOs;
using hello2.DTOs.CompanyDTOs;
using hello2.Models;
using Microsoft.AspNetCore.Mvc;

namespace hello2.Controllers
{
    [ApiController]
    [Route("api/companies")]
    public class CompanyController :ControllerBase
    {
        private readonly AppDbContext _context;
        public CompanyController(AppDbContext contect)
        {
            _context = contect;
        }

        [HttpPost] // add company
        public IActionResult Create(CreateCompanyDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var company = new Company
            {
                Name = dto.Name,
                City = dto.City,
                Address = dto.Address,
                Email = dto.Email,
                Phone = dto.Phone,
            };
            _context.Companies.Add(company);
            _context.SaveChanges();
            return Ok(company);
        }

        [HttpGet] // select les companies
        public IActionResult getAll()
        {
            var companies = _context.Companies.Select(c => new CompanyDto
            {
                Id = c.id,
                Name = c.Name,
                City = c.City,
                Email = c.Email,
                Address = c.Address,
                Phone = c.Phone,
            }).ToList();
            return Ok(companies);
        }

        [HttpDelete("{id}")] // delete company
        public IActionResult DeleteComany(int id)
        {
            var company = _context.Companies.Find(id);
            if (company == null)
                return NotFound("company n'exist pas ");
            _context.Companies.Remove(company);
            _context.SaveChanges();
            return Ok("this company deleted avec succes ");
        }

        [HttpPut("{id}")]// edit company

        public IActionResult update(UpdateCompanyDto dto,int id)
        {
            var company = _context.Companies.Find(id);
            if (company == null)
                return NotFound("company n'ixist pas ");

            if(dto.Name != null)
                company.Name = dto.Name;

            if(dto.City != null)
                company.City = dto.City;

            if(dto.Address != null)
                company.Address = dto.Address;

            if (dto.Email != null)
                company.Email = dto.Email;

            if (dto.Phone != null)
                company.Phone = dto.Phone;

            _context.SaveChanges();
            var result = new CompanyDto
            {
                Name = company.Name,
                City = company.City,
                Address = company.Address,
                Email = company.Email,
                Phone = company.Phone
            };

            return Ok(result);
        }
    }
}
