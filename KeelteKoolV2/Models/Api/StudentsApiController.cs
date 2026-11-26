using KeelteKoolV2.Core.Domain;
using KeelteKoolV2.Core.DTO;
using KeelteKoolV2.Core.ServiceInterface;
using KeelteKoolV2.Data;
using KeelteKoolV2.Models.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KeelteKoolV2.Controllers.Api
{
    // API kontroller Swaggeri jaoks. MVC StudentsController (vaated) jääb muutmata.
    [ApiController]
    [Route("api/students")]
    [Produces("application/json")]
    public class StudentsApiController : ControllerBase
    {
        private readonly KeelteKoolV2Context _context;
        private readonly IStudentsServices _studentsServices;

        public StudentsApiController(
            KeelteKoolV2Context context,
            IStudentsServices studentsServices)
        {
            _context = context;
            _studentsServices = studentsServices;
        }

        // GET api/students
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Student>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Student>>> GetAll()
        {
            var students = await _context.Students
                .OrderBy(x => x.LastName)
                .ToListAsync();

            return Ok(students);
        }

        // GET api/students/{id}
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(Student), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Student>> GetById(Guid id)
        {
            var student = await _studentsServices.DetailAsync(id);

            if (student == null)
            {
                return NotFound(new { message = $"Õpilast id-ga {id} ei leitud." });
            }

            return Ok(student);
        }

        // POST api/students
        [HttpPost]
        [ProducesResponseType(typeof(Student), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Student>> Create([FromBody] StudentRequest request)
        {
            var dto = new StudentDTO
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                UserID = request.UserID
            };

            var result = await _studentsServices.Create(dto);

            if (result == null)
            {
                return BadRequest(new { message = "Õpilast ei õnnestunud luua." });
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // PUT api/students/{id}
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(Student), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Student>> Update(Guid id, [FromBody] StudentRequest request)
        {
            var dto = new StudentDTO
            {
                Id = id,
                FirstName = request.FirstName,
                LastName = request.LastName,
                UserID = request.UserID
            };

            var result = await _studentsServices.Update(dto);

            if (result == null)
            {
                return NotFound(new { message = $"Õpilast id-ga {id} ei leitud." });
            }

            return Ok(result);
        }

        // DELETE api/students/{id}
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _studentsServices.Delete(id);

            if (result == null)
            {
                return NotFound(new { message = $"Õpilast id-ga {id} ei leitud." });
            }

            return NoContent();
        }
    }
}