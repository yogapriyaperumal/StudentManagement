
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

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

    // POST: api/students
    [HttpPost]
    public async Task<IActionResult> AddStudent(Student student)
    {
        // 1. Validate student details
        if (string.IsNullOrWhiteSpace(student.StudentName) ||
            string.IsNullOrWhiteSpace(student.Email))
        {
            return BadRequest(new
            {
                message = "Student name and email are required"
            });
        }

        // 2. Check whether department exists
        var departmentExists = await _context.Departments
            .AnyAsync(d => d.DepartmentId == student.DepartmentId);

        if (!departmentExists)
        {
            return BadRequest(new
            {
                message = "Invalid department ID"
            });
        }

        // 3. Check duplicate email
        var emailExists = await _context.Students
            .AnyAsync(s => s.Email == student.Email);

        if (emailExists)
        {
            return Conflict(new
            {
                message = "Email already exists"
            });
        }

        // 4. Add student to database
        _context.Students.Add(student);

        await _context.SaveChangesAsync();

        // 5. Return success response
        return CreatedAtAction(
            nameof(GetStudentById),
            new { id = student.StudentId },
            new
            {
                student.StudentId,
                student.StudentName,
                student.Email,
                student.DepartmentId
            });
    }

    // PUT: api/students/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStudent(int id, Student student)
    {
        // 1. Find existing student
        var existingStudent = await _context.Students
            .FindAsync(id);

        if (existingStudent == null)
        {
            return NotFound(new
            {
                message = "Student not found"
            });
        }

        // 2. Validate required fields
        if (string.IsNullOrWhiteSpace(student.StudentName) ||
            string.IsNullOrWhiteSpace(student.Email))
        {
            return BadRequest(new
            {
                message = "Student name and email are required"
            });
        }

        // 3. Check department
        var departmentExists = await _context.Departments
            .AnyAsync(d => d.DepartmentId == student.DepartmentId);

        if (!departmentExists)
        {
            return BadRequest(new
            {
                message = "Invalid department ID"
            });
        }

        // 4. Check duplicate email (excluding current student)
        var emailExists = await _context.Students
            .AnyAsync(s => s.Email == student.Email &&
                           s.StudentId != id);

        if (emailExists)
        {
            return Conflict(new
            {
                message = "Email already exists"
            });
        }

        // 5. Update existing student
        existingStudent.StudentName = student.StudentName;
        existingStudent.Email = student.Email;
        existingStudent.DepartmentId = student.DepartmentId;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Student updated successfully",
            existingStudent.StudentId,
            existingStudent.StudentName,
            existingStudent.Email,
            existingStudent.DepartmentId
        });
    }

    // DELETE: api/students/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        // 1. Find student
        var student = await _context.Students.FindAsync(id);

        // 2. Check whether student exists
        if (student == null)
        {
            return NotFound(new
            {
                message = "Student not found"
            });
        }

        // 3. Delete student
        _context.Students.Remove(student);

        // 4. Save changes
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Student deleted successfully"
        });
    }


}
