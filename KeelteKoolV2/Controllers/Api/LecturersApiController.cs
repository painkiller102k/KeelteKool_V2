using KeelteKoolV2.Core.Domain;
using KeelteKoolV2.Core.DTO;
using KeelteKoolV2.Core.ServiceInterface;
using KeelteKoolV2.Data;
using KeelteKoolV2.Models.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KeelteKoolV2.Controllers.Api
{
    // API kontroller Swaggeri jaoks. MVC LecturersController (vaated) jääb muutmata.
    [ApiController]
    [Route("api/lecturers")]
    [Produces("application/json")]
    public class LecturersApiController : ControllerBase
    {
        private readonly KeelteKoolV2Context _context;
        private readonly ILecturersServices _lecturersServices;

        public LecturersApiController(
            KeelteKoolV2Context context,
            ILecturersServices lecturersServices)
        {
            _context = context;
            _lecturersServices = lecturersServices;
        }

        // GET api/lecturers
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Lecturer>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Lecturer>>> GetAll()
        {
            var lecturers = await _context.Lecturers
                .OrderBy(x => x.LastName)
                .ToListAsync();

            return Ok(lecturers);
        }

        // GET api/lecturers/{id}
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(Lecturer), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Lecturer>> GetById(Guid id)
        {
            var lecturer = await _lecturersServices.DetailAsync(id);

            if (lecturer == null)
            {
                return NotFound(new { message = $"Lektorit id-ga {id} ei leitud." });
            }

            return Ok(lecturer);
        }

        // POST api/lecturers
        [HttpPost]
        [ProducesResponseType(typeof(Lecturer), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Lecturer>> Create([FromBody] LecturerRequest request)
        {
            var dto = new LecturerDTO
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Qualifications = request.Qualifications,
                UserID = request.UserID
            };

            var result = await _lecturersServices.Create(dto);

            if (result == null)
            {
                return BadRequest(new { message = "Lektorit ei õnnestunud luua." });
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // PUT api/lecturers/{id}
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(Lecturer), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Lecturer>> Update(Guid id, [FromBody] LecturerRequest request)
        {
            var dto = new LecturerDTO
            {
                Id = id,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Qualifications = request.Qualifications,
                UserID = request.UserID
            };

            var result = await _lecturersServices.Update(dto);

            if (result == null)
            {
                return NotFound(new { message = $"Lektorit id-ga {id} ei leitud." });
            }

            return Ok(result);
        }

        // DELETE api/lecturers/{id}
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _lecturersServices.Delete(id);

            if (result == null)
            {
                return NotFound(new { message = $"Lektorit id-ga {id} ei leitud." });
            }

            return NoContent();
        }
    }
}