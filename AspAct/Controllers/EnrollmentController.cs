using AspAct.Data;
using AspAct.Models.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspAct.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Enrollments
        [HttpGet]
        public async Task<IActionResult> GetEnrollments()
        {
            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .ToListAsync();

            return Ok(enrollments);
        }

        // GET: api/Enrollments/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetEnrollmentById(Guid id)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.EnrollmentId == id);

            if (enrollment == null)
                return NotFound();

            return Ok(enrollment);
        }

        // POST: api/Enrollments
        [HttpPost]
        public async Task<IActionResult> CreateEnrollment([FromBody] Enrollment enrollment)
        {
            if (enrollment == null)
                return BadRequest();

            var studentExists = await _context.Students
                .AnyAsync(s => s.StudentId == enrollment.StudentId);

            if (!studentExists)
                return BadRequest("Invalid StudentId");

            var courseExists = await _context.Courses
                .AnyAsync(c => c.CourseId == enrollment.CourseId);

            if (!courseExists)
                return BadRequest("Invalid CourseId");

            enrollment.EnrollmentId = Guid.NewGuid();

            await _context.Enrollments.AddAsync(enrollment);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEnrollmentById),
                new { id = enrollment.EnrollmentId },
                enrollment);
        }

        // DELETE: api/Enrollments/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteEnrollment(Guid id)
        {
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.EnrollmentId == id);

            if (enrollment == null)
                return NotFound();

            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}