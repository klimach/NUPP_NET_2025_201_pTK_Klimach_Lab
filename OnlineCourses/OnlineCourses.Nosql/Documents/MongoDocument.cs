using MongoDB.Bson.Serialization.Attributes;

namespace OnlineCourses.Nosql.Documents;

public abstract class MongoDocument
{
    [BsonId]
    public int Id { get; set; }
}
