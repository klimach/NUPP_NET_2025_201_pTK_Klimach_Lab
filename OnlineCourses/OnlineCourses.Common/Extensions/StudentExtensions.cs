using OnlineCourses.Common.Entities;

namespace OnlineCourses.Common.Extensions;

public static class StudentExtensions
{
    // метод розширення
    public static string GetShortInfo(this Student student)
    {
        return $"{student.FirstName} {student.LastName} ({student.Email}), вік: {student.Age}";
    }

    // метод розширення
    public static bool IsAdultStudent(this Student student)
    {
        return Student.IsAdult(student.Age);
    }
}
