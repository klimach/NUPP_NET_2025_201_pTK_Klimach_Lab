using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineCourses.Infrastructure;
using OnlineCourses.Infrastructure.Models;
using OnlineCourses.Infrastructure.Services;
using OnlineCourses.REST.Models;
using OnlineCourses.REST.Models.Student;

namespace OnlineCourses.REST.Controllers;

[ApiController]
[Route("api/students")]
[Authorize]
[Produces("application/json")]
public class StudentsController : ControllerBase
{
    private readonly ICrudServiceAsync<StudentModel> _service;
    private readonly OnlineCoursesContext _context;

    public StudentsController(
        ICrudServiceAsync<StudentModel> service,
        OnlineCoursesContext context)
    {
        _service = service;
        _context = context;
    }

    // GET /api/students — лише Admin або Instructor
    [HttpGet]
    [Authorize(Roles = Roles.Admin + "," + Roles.Instructor)]
    [ProducesResponseType(typeof(IEnumerable<StudentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IEnumerable<StudentDto>>> GetAll([FromQuery] int? page, [FromQuery] int? pageSize)
    {
        var query = _context.Students.AsNoTracking().Include(s => s.Profile);

        if (page is not null && pageSize is not null)
        {
            if (page < 1 || pageSize < 1) return BadRequest("page та pageSize мають бути >= 1");
            var paged = await query.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value).ToListAsync();
            return Ok(paged.Select(m => m.ToDto()));
        }

        var all = await query.ToListAsync();
        return Ok(all.Select(m => m.ToDto()));
    }

    // GET /api/students/{id}
    [HttpGet("{id:int}", Name = "GetStudentById")]
    [ProducesResponseType(typeof(StudentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentDto>> GetById(int id)
    {
        var student = await _context.Students
            .AsNoTracking()
            .Include(s => s.Profile)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student is null) return NotFound();
        return Ok(student.ToDto());
    }

    // POST /api/students — створює запис студента; будь-який авторизований користувач
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(StudentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StudentDto>> Create([FromBody] StudentCreateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        if (await _context.Students.AnyAsync(s => s.Email == dto.Email))
            return Conflict(new { error = $"Студент із Email '{dto.Email}' вже існує." });

        var model = dto.ToModel();
        var created = await _service.CreateAsync(model);
        if (!created) return Problem("Не вдалося створити студента.", statusCode: StatusCodes.Status500InternalServerError);

        return CreatedAtRoute("GetStudentById", new { id = model.Id }, model.ToDto());
    }

    // PUT /api/students/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] StudentUpdateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var existing = await _service.ReadAsync(id);
        if (existing is null) return NotFound();

        existing.FirstName = dto.FirstName;
        existing.LastName = dto.LastName;
        existing.Age = dto.Age;

        var ok = await _service.UpdateAsync(existing);
        if (!ok) return Problem("Не вдалося оновити студента.", statusCode: StatusCodes.Status500InternalServerError);

        return NoContent();
    }

    // DELETE /api/students/{id} — лише Admin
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
        if (!ok) return Problem("Не вдалося видалити студента.", statusCode: StatusCodes.Status500InternalServerError);

        return NoContent();
    }
}
