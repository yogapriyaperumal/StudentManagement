
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;

namespace StudentManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public StudentsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/students
    [HttpGet]
    public async Task<IActionResult> GetStudents()
    {
        var students = await _context.Students
            .Include(s => s.Department)
            .Select(s => new
            {
                s.StudentId,
                s.StudentName,
                s.Email,
                DepartmentName = s.Department!.DepartmentName
            })
            .ToListAsync();

        return Ok(students);
    }

    // GET: api/students/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetStudentById(int id)
    {
        var student = await _context.Students
            .Include(s => s.Department)
            .Where(s => s.StudentId == id)
            .Select(s => new
            {
                s.StudentId,
                s.StudentName,
                s.Email,
                DepartmentName = s.Department!.DepartmentName
            })
            .FirstOrDefaultAsync();

        if (student == null)
        {
            return NotFound(new
            {
                message = "Student not found"
            });
        }

        return Ok(student);
    }
}
