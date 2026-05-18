using System.ComponentModel.DataAnnotations;

namespace OnlineCourses.REST.Models.Course;

// Інструктор та платформа не редагуються через цей endpoint —
// для зміни інструктора чи перенесення курсу між платформами існують окремі дії.
public class OnlineCourseUpdateDto
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 10_000)]
    public int DurationHours { get; set; }

    [Range(0, 1_000_000)]
    public decimal Price { get; set; }

    [Range(0, 100_000)]
    public int VideoLessonsCount { get; set; }

    public bool HasCertificate { get; set; }
}
