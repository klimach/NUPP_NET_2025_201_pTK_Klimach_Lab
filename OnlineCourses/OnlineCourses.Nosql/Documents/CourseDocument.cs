using MongoDB.Bson.Serialization.Attributes;

namespace OnlineCourses.Nosql.Documents;

[BsonDiscriminator(RootClass = true)]
[BsonKnownTypes(typeof(OnlineCourseDocument), typeof(OfflineCourseDocument))]
public class CourseDocument : MongoDocument
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationHours { get; set; }
    public decimal Price { get; set; }

    // Денормалізовано: інструктор вбудований у документ курсу (NoSQL стиль)
    public InstructorEmbed? Instructor { get; set; }
}

public class OnlineCourseDocument : CourseDocument
{
    public string Platform { get; set; } = string.Empty;
    public int VideoLessonsCount { get; set; }
    public bool HasCertificate { get; set; }
}

public class OfflineCourseDocument : CourseDocument
{
    public string Location { get; set; } = string.Empty;
    public string Schedule { get; set; } = string.Empty;
    public int RoomNumber { get; set; }
}

public class InstructorEmbed
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
