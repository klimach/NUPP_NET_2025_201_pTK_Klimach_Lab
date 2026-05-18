namespace OnlineCourses.Nosql.Documents;

public class StudentDocument : MongoDocument
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }

    // 1:1 — профіль вбудовано в документ студента
    public StudentProfileEmbed? Profile { get; set; }

    // N:N зв'язок — список ідентифікаторів курсів, на які записаний студент
    public List<EnrollmentEmbed> Enrollments { get; set; } = new();
}

public class StudentProfileEmbed
{
    public string Bio { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }
}

public class EnrollmentEmbed
{
    public int CourseId { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public int ProgressPercent { get; set; }
}
