using System.ComponentModel.DataAnnotations;

namespace OnlineCourses.REST.Models.Student;

// Окрема модель: без можливості перевизначити Email чи Profile
// (це робить інші endpoints).
public class StudentUpdateDto
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Range(1, 120)]
    public int Age { get; set; }
}
