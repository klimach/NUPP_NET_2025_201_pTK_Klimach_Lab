using System.ComponentModel.DataAnnotations;

namespace OnlineCourses.REST.Models.Instructor;

public class InstructorUpdateDto
{
    [Required, MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = string.Empty;
}
