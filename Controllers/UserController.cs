using Microsoft.AspNetCore.Mvc;

namespace hello1.Controllers;

using hello2.DataBase;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/user")]

public class UserController : ControllerBase
{
    private readonly AppDbContext _context; // variable pour communique avec DB
    public UserController(AppDbContext context) // if this class need DB , he is will select DB from Procram.cs
    {
        _context = context;
    }

    [HttpGet]
    public string index()
    {
        return "API travaille avec secces";
    }

    [HttpGet("test-connection")]
    public IActionResult TestConnection()  // try connection
    {
        try
        {
            _context.Database.CanConnect(); // if connect => true 
            return Ok("Database connection avec succes");
        }
        catch (Exception ex) // if not connect => Exception
        {
            return BadRequest("Database connection error  : " + ex.Message);
        }
    }
}

