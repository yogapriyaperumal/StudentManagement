using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;

namespace StudentManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatabaseTestController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Constructor Dependency Injection
        public DatabaseTestController(AppDbContext context)
        {
            _context = context;
        }

        // TEST 1: Check database connectivity
        [HttpGet("connection")]
        public async Task<IActionResult> CheckConnection()
        {
            try
            {
                bool isConnected = await _context.Database.CanConnectAsync();

                if (isConnected)
                {
                    return Ok(new
                    {
                        Message = "Database connection successful!",
                        Database = "StudentManagementDb",
                        Status = "Connected"
                    });
                }

                return StatusCode(503, new
                {
                    Message = "Unable to connect to database",
                    Status = "Disconnected"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    Message = "Database connection failed. Check connection settings.",
                    Status = "Error"
                });
            }
        }

        // TEST 2: Check whether Students table is accessible
        [HttpGet("students-count")]
        public async Task<IActionResult> GetStudentsCount()
        {
            try
            {
                int count = await _context.Students.CountAsync();

                return Ok(new
                {
                    Message = "Students table accessed successfully!",
                    TotalStudents = count
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    Message = "Unable to access Students table."
                });
            }
        }
    }
}