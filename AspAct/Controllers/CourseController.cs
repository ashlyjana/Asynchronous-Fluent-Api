using AspAct.Data;
using AspAct.Models.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspAct.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Courses
        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _context.Courses.ToListAsync();
            return Ok(courses);
        }

        // GET: api/Courses/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetCourseById(Guid id)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course == null)
                return NotFound();

            return Ok(course);
        }

        // POST: api/Courses
        [HttpPost]
        public async Task<IActionResult> CreateCourse([FromBody] Course course)
        {
            if (course == null)
                return BadRequest();

            course.CourseId = Guid.NewGuid();

            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCourseById),
                new { id = course.CourseId },
                course);
        }

        // PUT: api/Courses/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCourse(Guid id, [FromBody] Course course)
        {
            if (course == null || id != course.CourseId)
                return BadRequest();

            var existingCourse = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (existingCourse == null)
                return NotFound();

            existingCourse.Code = course.Code;
            existingCourse.Title = course.Title;
            existingCourse.Units = course.Units;

            await _context.SaveChangesAsync();

            return Ok(existingCourse);
        }

        // DELETE: api/Courses/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCourse(Guid id)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course == null)
                return NotFound();

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}