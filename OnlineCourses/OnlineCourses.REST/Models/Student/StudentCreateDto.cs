using System.ComponentModel.DataAnnotations;

namespace OnlineCourses.REST.Models.Student;

public class StudentCreateDto
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Range(1, 120)]
    public int Age { get; set; }

    // Опціональне створення профілю в одному запиті
    public StudentProfileCreateDto? Profile { get; set; }
}

public class StudentProfileCreateDto
{
    [MaxLength(1000)]
    public string Bio { get; set; } = string.Empty;

    [MaxLength(500), Url]
    public string AvatarUrl { get; set; } = string.Empty;
}
