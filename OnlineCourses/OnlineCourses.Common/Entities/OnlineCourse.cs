namespace OnlineCourses.Common.Entities;

public class OnlineCourse : Course
{
    public string Platform { get; set; } = string.Empty;
    public int VideoLessonsCount { get; set; }
    public bool HasCertificate { get; set; }

    // конструктор без параметрів
    public OnlineCourse() { }

    // конструктор з параметрами
    public OnlineCourse(string title, string description, int durationHours, decimal price,
        string platform, int videoLessonsCount, bool hasCertificate)
        : base(title, description, durationHours, price)
    {
        Platform = platform;
        VideoLessonsCount = videoLessonsCount;
        HasCertificate = hasCertificate;
    }

    private static readonly string[] _titles =
    {
        "C# для початківців", "Поглиблений .NET", "ASP.NET Core API", "Entity Framework Core",
        "Алгоритми і структури даних", "Багатопотоковість у C#", "LINQ майстер-клас", "Unit-тестування"
    };

    private static readonly string[] _platforms = { "Udemy", "Coursera", "Prometheus", "EdX", "Pluralsight" };

    public static OnlineCourse CreateNew()
    {
        var rnd = Random.Shared;
        var title = _titles[rnd.Next(_titles.Length)];
        var platform = _platforms[rnd.Next(_platforms.Length)];
        return new OnlineCourse(
            title: title,
            description: $"Опис курсу «{title}» на платформі {platform}",
            durationHours: rnd.Next(10, 200),
            price: rnd.Next(500, 10_000),
            platform: platform,
            videoLessonsCount: rnd.Next(10, 300),
            hasCertificate: rnd.Next(2) == 1);
    }

    public void StartLearning()
    {
        Console.WriteLine($"Починаємо навчання на платформі {Platform}. Курс: {Title}. Уроків: {VideoLessonsCount}.");
    }

    public override string GetCourseInfo()
    {
        return $"[Онлайн] {Title} | {Platform} | {VideoLessonsCount} уроків | {DurationHours} год | {Price:C} | Сертифікат: {(HasCertificate ? "так" : "ні")}";
    }

    public override string ToString()
    {
        return $"{base.ToString()}, Платформа={Platform}, Відео={VideoLessonsCount}, Сертифікат={HasCertificate}";
    }
}
