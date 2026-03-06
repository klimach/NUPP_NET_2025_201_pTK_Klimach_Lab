namespace OnlineCourses.Common.Entities;

public class OfflineCourse : Course
{
    public string Location { get; set; } = string.Empty;
    public string Schedule { get; set; } = string.Empty;
    public int RoomNumber { get; set; }

    // конструктор без параметрів
    public OfflineCourse() { }

    // конструктор з параметрами
    public OfflineCourse(string title, string description, int durationHours, decimal price,
        string location, string schedule, int roomNumber)
        : base(title, description, durationHours, price)
    {
        Location = location;
        Schedule = schedule;
        RoomNumber = roomNumber;
    }

    public void OpenClassroom()
    {
        Console.WriteLine($"Відкриваємо аудиторію №{RoomNumber} у {Location}. Розклад: {Schedule}. Курс: {Title}.");
    }

    public override string GetCourseInfo()
    {
        return $"[Офлайн] {Title} | {Location} | Ауд. {RoomNumber} | {DurationHours} год | {Price:C}";
    }

    public override string ToString()
    {
        return $"{base.ToString()}, Місце={Location}, Розклад={Schedule}, Аудиторія={RoomNumber}";
    }
}
