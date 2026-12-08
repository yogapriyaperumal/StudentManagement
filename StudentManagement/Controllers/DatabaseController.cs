
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;

namespace StudentManagement.Controllers;

[ApiController]
[Route("api/database")]
public class DatabaseController : ControllerBase
{
    private readonly AppDbContext _context;

    public DatabaseController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("health")]
    public async Task<IActionResult> CheckDatabase()
    {
        bool connected = await _context.Database.CanConnectAsync();

        if (!connected)
        {
            return StatusCode(503, new
            {
                message = "Database connection failed"
            });
        }

        return Ok(new
        {
            message = "Database connected successfully",
            database = _context.Database.GetDbConnection().Database
        });
    }
}
