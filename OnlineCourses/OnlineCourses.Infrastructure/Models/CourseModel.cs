namespace OnlineCourses.Infrastructure.Models;

public class CourseModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationHours { get; set; }
    public decimal Price { get; set; }

    public int InstructorId { get; set; }
    public InstructorModel? Instructor { get; set; }

    public ICollection<EnrollmentModel> Enrollments { get; set; } = new List<EnrollmentModel>();
}
