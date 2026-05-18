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

    private static readonly string[] _firstNames =
    {
        "Олексій", "Марія", "Андрій", "Олена", "Іван", "Софія", "Дмитро",
        "Юлія", "Микола", "Катерина", "Сергій", "Тетяна", "Артем", "Ольга"
    };

    private static readonly string[] _lastNames =
    {
        "Петренко", "Коваленко", "Шевченко", "Бондаренко", "Мельник",
        "Іваненко", "Кравченко", "Ткаченко", "Савченко", "Литвин"
    };

    // статичний метод-фабрика зі згенерованими даними
    public static Student CreateNew()
    {
        var rnd = Random.Shared;
        var first = _firstNames[rnd.Next(_firstNames.Length)];
        var last = _lastNames[rnd.Next(_lastNames.Length)];
        var email = $"{first.ToLowerInvariant()}.{last.ToLowerInvariant()}{rnd.Next(1000, 9999)}@example.com";
        var age = rnd.Next(16, 60);
        return new Student(first, last, email, age);
    }

    public override string ToString()
    {
        return $"Id={Id}, Ім'я={FirstName} {LastName}, Email={Email}, Вік={Age}";
    }
}
