namespace OnlineCourses.Infrastructure.Models;

public class StudentModel
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }

    public StudentProfileModel? Profile { get; set; }

    public ICollection<EnrollmentModel> Enrollments { get; set; } = new List<EnrollmentModel>();
}
