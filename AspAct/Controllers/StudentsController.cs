using AspAct.Data;
using AspAct.Models.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspAct.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Students
        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }

        // GET: api/Students/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetStudentById(Guid id)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // POST: api/Students
        [HttpPost]
        public async Task<IActionResult> CreateStudent([FromBody] Student student)
        {
            if (student == null)
                return BadRequest();

            student.StudentId = Guid.NewGuid();

            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudentById),
                new { id = student.StudentId },
                student);
        }

        // PUT: api/Students/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateStudent(Guid id, [FromBody] Student student)
        {
            if (student == null || id != student.StudentId)
                return BadRequest();

            var existingStudent = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (existingStudent == null)
                return NotFound();

            existingStudent.StudentNo = student.StudentNo;
            existingStudent.FirstName = student.FirstName;
            existingStudent.MiddleName = student.MiddleName;
            existingStudent.LastName = student.LastName;
            existingStudent.Gender = student.Gender;
            existingStudent.BirthDate = student.BirthDate;
            existingStudent.Email = student.Email;

            await _context.SaveChangesAsync();

            return Ok(existingStudent);
        }

        // DELETE: api/Students/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteStudent(Guid id)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentId == id);

            if (student == null)
                return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}