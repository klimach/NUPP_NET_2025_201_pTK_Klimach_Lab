using OnlineCourses.Common.Interfaces;

namespace OnlineCourses.Common.Entities;

public class Course : IEntity
{
    // статичне поле
    private static int _totalCount;

    // статичний конструктор
    static Course()
    {
        Console.WriteLine("[Course] Статичний конструктор: система курсів ініціалізована.");
    }

    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationHours { get; set; }
    public decimal Price { get; set; }

    // конструктор без параметрів
    public Course()
    {
        Id = Guid.NewGuid();
        _totalCount++;
    }

    // конструктор з параметрами
    public Course(string title, string description, int durationHours, decimal price) : this()
    {
        Title = title;
        Description = description;
        DurationHours = durationHours;
        Price = price;
    }

    // статичний метод
    public static int GetTotalCount() => _totalCount;

    public virtual string GetCourseInfo()
    {
        return $"[Курс] {Title} | {DurationHours} год | {Price:C}";
    }

    public override string ToString()
    {
        return $"Id={Id}, Назва={Title}, Опис={Description}, Тривалість={DurationHours} год, Ціна={Price:C}";
    }
}
