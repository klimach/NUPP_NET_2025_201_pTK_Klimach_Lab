namespace OnlineCourses.REST.Models.Course;

public class OnlineCourseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationHours { get; set; }
    public decimal Price { get; set; }

    public int InstructorId { get; set; }
    public string? InstructorFullName { get; set; }

    public string Platform { get; set; } = string.Empty;
    public int VideoLessonsCount { get; set; }
    public bool HasCertificate { get; set; }
}
