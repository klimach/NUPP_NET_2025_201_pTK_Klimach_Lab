namespace OnlineCourses.Infrastructure.Models;

public class EnrollmentModel
{
    public int Id { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public int ProgressPercent { get; set; }

    public int StudentId { get; set; }
    public StudentModel? Student { get; set; }

    public int CourseId { get; set; }
    public CourseModel? Course { get; set; }
}
