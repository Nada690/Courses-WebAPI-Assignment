using CourseApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var courses = await _context.Courses.ToListAsync();
            if (courses == null || courses.Count == 0)
            {
                return NotFound(); // 404
            }

            return Ok(courses); // 200
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
            {
                return NotFound(); // 404
            }

            return Ok(course); // 200
        }

        [HttpGet("ByName/{name}")]
        public async Task<IActionResult> CourseByName(string name)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.Crs_name == name);

            if (course == null)
            {
                return NotFound(); // 404
            }

            return Ok(course); // 200
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Course course)
        {
            if (course == null)
            {
                return BadRequest(); // 400
            }

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return StatusCode(201); // 201
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Course course)
        {
            if (course == null || id != course.ID)
            {
                return BadRequest(); // 400
            }

            var existingCourse = await _context.Courses.FindAsync(id);
            if (existingCourse == null)
            {
                return NotFound(); // 404
            }

            existingCourse.Crs_name = course.Crs_name;
            existingCourse.Crs_desc = course.Crs_desc;
            existingCourse.Duration = course.Duration;

            await _context.SaveChangesAsync();

            return NoContent(); // 204
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound(); // 404
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            var courses = await _context.Courses.ToListAsync();
            return Ok(courses); // 200
        }
    }
}
