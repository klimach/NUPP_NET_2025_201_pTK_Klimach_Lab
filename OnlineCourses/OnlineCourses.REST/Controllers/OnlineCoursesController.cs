using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineCourses.Infrastructure;
using OnlineCourses.Infrastructure.Models;
using OnlineCourses.Infrastructure.Services;
using OnlineCourses.REST.Models;
using OnlineCourses.REST.Models.Course;

namespace OnlineCourses.REST.Controllers;

[ApiController]
[Route("api/online-courses")]
[Produces("application/json")]
public class OnlineCoursesController : ControllerBase
{
    private readonly ICrudServiceAsync<OnlineCourseModel> _service;
    private readonly OnlineCoursesContext _context;

    public OnlineCoursesController(
        ICrudServiceAsync<OnlineCourseModel> service,
        OnlineCoursesContext context)
    {
        _service = service;
        _context = context;
    }

    // GET /api/online-courses — публічний каталог
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<OnlineCourseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<OnlineCourseDto>>> GetAll([FromQuery] int? page, [FromQuery] int? pageSize)
    {
        var query = _context.OnlineCourses.AsNoTracking().Include(c => c.Instructor);

        if (page is not null && pageSize is not null)
        {
            if (page < 1 || pageSize < 1) return BadRequest("page та pageSize мають бути >= 1");
            var paged = await query.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value).ToListAsync();
            return Ok(paged.Select(m => m.ToDto()));
        }

        var all = await query.ToListAsync();
        return Ok(all.Select(m => m.ToDto()));
    }

    // GET /api/online-courses/{id} — публічно
    [HttpGet("{id:int}", Name = "GetOnlineCourseById")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(OnlineCourseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OnlineCourseDto>> GetById(int id)
    {
        var course = await _context.OnlineCourses
            .AsNoTracking()
            .Include(c => c.Instructor)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course is null) return NotFound();
        return Ok(course.ToDto());
    }

    // POST /api/online-courses — лише Admin або Instructor можуть створювати курс
    [HttpPost]
    [Authorize(Roles = Roles.Admin + "," + Roles.Instructor)]
    [ProducesResponseType(typeof(OnlineCourseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<OnlineCourseDto>> Create([FromBody] OnlineCourseCreateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        if (!await _context.Instructors.AnyAsync(i => i.Id == dto.InstructorId))
            return BadRequest(new { error = $"Інструктор з Id={dto.InstructorId} не існує." });

        var model = dto.ToModel();
        var created = await _service.CreateAsync(model);
        if (!created) return Problem("Не вдалося створити курс.", statusCode: StatusCodes.Status500InternalServerError);

        // підвантажуємо інструктора для повного DTO
        await _context.Entry(model).Reference(c => c.Instructor).LoadAsync();

        return CreatedAtRoute("GetOnlineCourseById", new { id = model.Id }, model.ToDto());
    }

    // PUT /api/online-courses/{id} — лише Admin або Instructor
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin + "," + Roles.Instructor)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] OnlineCourseUpdateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var existing = await _service.ReadAsync(id);
        if (existing is null) return NotFound();

        existing.Title = dto.Title;
        existing.Description = dto.Description;
        existing.DurationHours = dto.DurationHours;
        existing.Price = dto.Price;
        existing.VideoLessonsCount = dto.VideoLessonsCount;
        existing.HasCertificate = dto.HasCertificate;

        var ok = await _service.UpdateAsync(existing);
        if (!ok) return Problem("Не вдалося оновити курс.", statusCode: StatusCodes.Status500InternalServerError);

        return NoContent();
    }

    // DELETE /api/online-courses/{id} — лише Admin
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
        if (!ok) return Problem("Не вдалося видалити курс.", statusCode: StatusCodes.Status500InternalServerError);

        return NoContent();
    }
}
