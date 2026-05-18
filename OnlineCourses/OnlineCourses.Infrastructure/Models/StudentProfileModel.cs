namespace OnlineCourses.Infrastructure.Models;

public class StudentProfileModel
{
    public int Id { get; set; }
    public string Bio { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }

    public int StudentId { get; set; }
    public StudentModel? Student { get; set; }
}
