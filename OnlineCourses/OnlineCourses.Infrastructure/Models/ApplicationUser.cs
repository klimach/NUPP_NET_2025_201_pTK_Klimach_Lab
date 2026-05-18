using Microsoft.AspNetCore.Identity;

namespace OnlineCourses.Infrastructure.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string Instructor = "Instructor";
    public const string Student = "Student";

    public static IReadOnlyList<string> All { get; } = new[] { Admin, Instructor, Student };
}
