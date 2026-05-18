using MongoDB.Driver;
using OnlineCourses.Nosql.Documents;

namespace OnlineCourses.Nosql;

public class MongoContext
{
    public IMongoDatabase Database { get; }

    public MongoContext(string connectionString, string databaseName)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Connection string не може бути порожнім.", nameof(connectionString));
        if (string.IsNullOrWhiteSpace(databaseName))
            throw new ArgumentException("Назва БД не може бути порожньою.", nameof(databaseName));

        var client = new MongoClient(connectionString);
        Database = client.GetDatabase(databaseName);
    }

    public IMongoCollection<CourseDocument> Courses => Database.GetCollection<CourseDocument>("courses");
    public IMongoCollection<StudentDocument> Students => Database.GetCollection<StudentDocument>("students");
}
