using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineCourses.Infrastructure.Models;
using OnlineCourses.Infrastructure.Services;
using OnlineCourses.REST.Models;
using OnlineCourses.REST.Models.Instructor;

namespace OnlineCourses.REST.Controllers;

[ApiController]
[Route("api/instructors")]
[Produces("application/json")]
public class InstructorsController : ControllerBase
{
    private readonly ICrudServiceAsync<InstructorModel> _service;

    public InstructorsController(ICrudServiceAsync<InstructorModel> service)
    {
        _service = service;
    }

    // GET /api/instructors — публічно (список викладачів видно всім)
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<InstructorDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<InstructorDto>>> GetAll([FromQuery] int? page, [FromQuery] int? pageSize)
    {
        if (page is not null && pageSize is not null)
        {
            if (page < 1 || pageSize < 1) return BadRequest("page та pageSize мають бути >= 1");
            var paged = await _service.ReadAllAsync(page.Value, pageSize.Value);
            return Ok(paged.Select(m => m.ToDto()));
        }

        var all = await _service.ReadAllAsync();
        return Ok(all.Select(m => m.ToDto()));
    }

    // GET /api/instructors/{id} — публічно
    [HttpGet("{id:int}", Name = "GetInstructorById")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(InstructorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InstructorDto>> GetById(int id)
    {
        var model = await _service.ReadAsync(id);
        if (model is null) return NotFound();
        return Ok(model.ToDto());
    }

    // POST /api/instructors — лише Admin
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(InstructorDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<InstructorDto>> Create([FromBody] InstructorCreateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var model = dto.ToModel();
        var created = await _service.CreateAsync(model);
        if (!created) return Problem("Не вдалося створити інструктора.", statusCode: StatusCodes.Status500InternalServerError);

        return CreatedAtRoute("GetInstructorById", new { id = model.Id }, model.ToDto());
    }

    // PUT /api/instructors/{id} — Admin або Instructor
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin + "," + Roles.Instructor)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] InstructorUpdateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var existing = await _service.ReadAsync(id);
        if (existing is null) return NotFound();

        existing.FullName = dto.FullName;
        existing.Email = dto.Email;

        var ok = await _service.UpdateAsync(existing);
        if (!ok) return Problem("Не вдалося оновити інструктора.", statusCode: StatusCodes.Status500InternalServerError);

        return NoContent();
    }

    // DELETE /api/instructors/{id} — лише Admin
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _service.ReadAsync(id);
        if (existing is null) return NotFound();

        var ok = await _service.RemoveAsync(existing);
        if (!ok) return Problem("Не вдалося видалити інструктора.", statusCode: StatusCodes.Status500InternalServerError);

        return NoContent();
    }
}
