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
