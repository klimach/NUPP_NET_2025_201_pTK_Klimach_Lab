namespace OnlineCourses.Infrastructure.Models;

public class InstructorModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public ICollection<CourseModel> Courses { get; set; } = new List<CourseModel>();
}
