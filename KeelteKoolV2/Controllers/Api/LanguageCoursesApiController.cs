using KeelteKoolV2.Core.Domain;
using KeelteKoolV2.Core.DTO;
using KeelteKoolV2.Core.ServiceInterface;
using KeelteKoolV2.Data;
using KeelteKoolV2.Models.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KeelteKoolV2.Controllers.Api
{
    // API kontroller Swaggeri jaoks. MVC LanguageCoursesController (vaated) jääb muutmata.
    [ApiController]
    [Route("api/languagecourses")]
    [Produces("application/json")]
    public class LanguageCoursesApiController : ControllerBase
    {
        private readonly KeelteKoolV2Context _context;
        private readonly ILanguageCoursesServices _languageCoursesServices;

        public LanguageCoursesApiController(
            KeelteKoolV2Context context,
            ILanguageCoursesServices languageCoursesServices)
        {
            _context = context;
            _languageCoursesServices = languageCoursesServices;
        }

        // GET api/languagecourses
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<LanguageCourse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<LanguageCourse>>> GetAll()
        {
            var courses = await _context.LanguageCourses
                .OrderBy(x => x.Keel)
                .ToListAsync();

            return Ok(courses);
        }

        // GET api/languagecourses/{id}
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(LanguageCourse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<LanguageCourse>> GetById(Guid id)
        {
            var course = await _languageCoursesServices.DetailsAsync(id);

            if (course == null)
            {
                return NotFound(new { message = $"Kursust id-ga {id} ei leitud." });
            }

            return Ok(course);
        }

        // POST api/languagecourses
        [HttpPost]
        [ProducesResponseType(typeof(LanguageCourse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<LanguageCourse>> Create([FromBody] LanguageCourseRequest request)
        {
            var dto = new LanguageCourseDTO
            {
                Nimetus = request.Nimetus,
                Keel = request.Keel,
                Tase = request.Tase,
                Kirjeldus = request.Kirjeldus
            };

            var result = await _languageCoursesServices.Create(dto);

            if (result == null)
            {
                return BadRequest(new { message = "Kursust ei õnnestunud luua." });
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // PUT api/languagecourses/{id}
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(LanguageCourse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<LanguageCourse>> Update(Guid id, [FromBody] LanguageCourseRequest request)
        {
            // Teenuse Update ei kontrolli, kas kursus on olemas, seega kontrollime siin.
            var existing = await _languageCoursesServices.DetailsAsync(id);

            if (existing == null)
            {
                return NotFound(new { message = $"Kursust id-ga {id} ei leitud." });
            }

            var dto = new LanguageCourseDTO
            {
                Id = id,
                Nimetus = request.Nimetus,
                Keel = request.Keel,
                Tase = request.Tase,
                Kirjeldus = request.Kirjeldus,
                CreatedAt = existing.CreatedAt
            };

            var result = await _languageCoursesServices.Update(dto);

            return Ok(result);
        }

        // DELETE api/languagecourses/{id}
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            // Teenuse Delete viskab vea, kui kursust pole, seega kontrollime enne.
            var existing = await _languageCoursesServices.DetailsAsync(id);

            if (existing == null)
            {
                return NotFound(new { message = $"Kursust id-ga {id} ei leitud." });
            }

            await _languageCoursesServices.Delete(id);

            return NoContent();
        }
    }
}