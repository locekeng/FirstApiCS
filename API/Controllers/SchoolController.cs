using API.Models;
using API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : ControllerBase
    {
        private readonly SchoolApiContext _context;

        public SchoolController(SchoolApiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<School>>> GetSchools()
        {
            return await _context.Schools.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<School>> GetSchoolById(int id)
        {
            var school = await _context.Schools.Where(s => s.Id.Equals(id)).FirstOrDefaultAsync();
            if (school == null)
            {
                return NotFound();
            }
            return school;
        }

        [HttpPost]
        public async Task<ActionResult<School>> CreateSchool(School school)
        {
            _context.Schools.Add(school);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSchoolById), new {id = school.Id}, school);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<School>> DeleteSchool(int id)
        {
            var school = await _context.Schools.FindAsync(id);
            if (school == null)
            {
                return NotFound();
            }
            _context.Schools.Remove(school);
            await _context.SaveChangesAsync();
            return NoContent();

        }
    }
}
