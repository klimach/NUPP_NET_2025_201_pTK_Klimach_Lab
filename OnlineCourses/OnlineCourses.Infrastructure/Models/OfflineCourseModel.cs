namespace OnlineCourses.Infrastructure.Models;

public class OfflineCourseModel : CourseModel
{
    public string Location { get; set; } = string.Empty;
    public string Schedule { get; set; } = string.Empty;
    public int RoomNumber { get; set; }
}
