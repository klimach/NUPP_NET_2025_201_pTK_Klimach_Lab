namespace OnlineCourses.Infrastructure.Models;

public class OnlineCourseModel : CourseModel
{
    public string Platform { get; set; } = string.Empty;
    public int VideoLessonsCount { get; set; }
    public bool HasCertificate { get; set; }
}
