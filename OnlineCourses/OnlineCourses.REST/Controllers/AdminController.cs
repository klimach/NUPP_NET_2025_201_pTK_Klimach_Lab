using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineCourses.Infrastructure.Models;
using OnlineCourses.REST.Models.Admin;

namespace OnlineCourses.REST.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = Roles.Admin)]
[Produces("application/json")]
public class AdminController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    // GET /api/admin/users/{email}/roles
    [HttpGet("users/{email}/roles")]
    [ProducesResponseType(typeof(UserRolesDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserRolesDto>> GetRoles(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null) return NotFound();
        var roles = await _userManager.GetRolesAsync(user);
        return Ok(new UserRolesDto
        {
            Email = user.Email!,
            FullName = user.FullName,
            Roles = roles
        });
    }

    // POST /api/admin/users/roles  (призначення ролі)
    [HttpPost("users/roles")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignRole([FromBody] AssignRoleDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        if (!Roles.All.Contains(dto.Role))
            return BadRequest(new { error = $"Невідома роль '{dto.Role}'. Дозволені: {string.Join(", ", Roles.All)}." });

        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null) return NotFound();

        if (await _userManager.IsInRoleAsync(user, dto.Role)) return NoContent();

        var result = await _userManager.AddToRoleAsync(user, dto.Role);
        if (!result.Succeeded)
            return Problem(string.Join("; ", result.Errors.Select(e => e.Description)),
                statusCode: StatusCodes.Status500InternalServerError);

        return NoContent();
    }

    // DELETE /api/admin/users/{email}/roles/{role}
    [HttpDelete("users/{email}/roles/{role}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveRole(string email, string role)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null) return NotFound();

        if (!await _userManager.IsInRoleAsync(user, role)) return NotFound();

        var result = await _userManager.RemoveFromRoleAsync(user, role);
        if (!result.Succeeded)
            return Problem(string.Join("; ", result.Errors.Select(e => e.Description)),
                statusCode: StatusCodes.Status500InternalServerError);

        return NoContent();
    }
}
