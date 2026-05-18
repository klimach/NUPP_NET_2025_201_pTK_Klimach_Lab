using OnlineCourses.Infrastructure.Models;
using OnlineCourses.REST.Models.Course;
using OnlineCourses.REST.Models.Instructor;
using OnlineCourses.REST.Models.Student;

namespace OnlineCourses.REST.Models;

internal static class DtoMapping
{
    public static InstructorDto ToDto(this InstructorModel model) => new()
    {
        Id = model.Id,
        FullName = model.FullName,
        Email = model.Email
    };

    public static InstructorModel ToModel(this InstructorCreateDto dto) => new()
    {
        FullName = dto.FullName,
        Email = dto.Email
    };

    public static StudentDto ToDto(this StudentModel model) => new()
    {
        Id = model.Id,
        FirstName = model.FirstName,
        LastName = model.LastName,
        Email = model.Email,
        Age = model.Age,
        Profile = model.Profile is null ? null : new StudentProfileDto
        {
            Id = model.Profile.Id,
            Bio = model.Profile.Bio,
            AvatarUrl = model.Profile.AvatarUrl,
            RegisteredAt = model.Profile.RegisteredAt
        }
    };

    public static StudentModel ToModel(this StudentCreateDto dto) => new()
    {
        FirstName = dto.FirstName,
        LastName = dto.LastName,
        Email = dto.Email,
        Age = dto.Age,
        Profile = dto.Profile is null ? null : new StudentProfileModel
        {
            Bio = dto.Profile.Bio,
            AvatarUrl = dto.Profile.AvatarUrl,
            RegisteredAt = DateTime.UtcNow
        }
    };

    public static OnlineCourseDto ToDto(this OnlineCourseModel model) => new()
    {
        Id = model.Id,
        Title = model.Title,
        Description = model.Description,
        DurationHours = model.DurationHours,
        Price = model.Price,
        InstructorId = model.InstructorId,
        InstructorFullName = model.Instructor?.FullName,
        Platform = model.Platform,
        VideoLessonsCount = model.VideoLessonsCount,
        HasCertificate = model.HasCertificate
    };

    public static OnlineCourseModel ToModel(this OnlineCourseCreateDto dto) => new()
    {
        Title = dto.Title,
        Description = dto.Description,
        DurationHours = dto.DurationHours,
        Price = dto.Price,
        InstructorId = dto.InstructorId,
        Platform = dto.Platform,
        VideoLessonsCount = dto.VideoLessonsCount,
        HasCertificate = dto.HasCertificate
    };
}
