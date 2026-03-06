using OnlineCourses.Common.Interfaces;

namespace OnlineCourses.Common.Entities;

public class Student : IEntity
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }

    // конструктор без параметрів
    public Student()
    {
        Id = Guid.NewGuid();
    }

    // конструктор з параметрами
    public Student(string firstName, string lastName, string email, int age) : this()
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Age = age;
    }

    public string GetFullName() => $"{FirstName} {LastName}";

    // статичний метод
    public static bool IsAdult(int age) => age >= 18;

    public override string ToString()
    {
        return $"Id={Id}, Ім'я={FirstName} {LastName}, Email={Email}, Вік={Age}";
    }
}
