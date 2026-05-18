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

    private static readonly string[] _titles =
    {
        "Алгоритми та структури даних", "Основи кібербезпеки", "Дискретна математика",
        "Бази даних", "Основи ШІ", "Хмарні технології", "DevOps практики"
    };

    private static readonly string[] _locations =
    {
        "НУПП, корпус А", "НУПП, корпус Б", "НУПП, корпус В", "IT-Hub Полтава", "Аудиторія №12"
    };

    private static readonly string[] _schedules =
    {
        "Щопонеділка 18:00–20:00", "Щовівторка 17:00–19:00",
        "Щосереди 18:00–20:00", "Щочетверга 19:00–21:00", "Щоп'ятниці 16:00–18:00"
    };

    public static OfflineCourse CreateNew()
    {
        var rnd = Random.Shared;
        var title = _titles[rnd.Next(_titles.Length)];
        return new OfflineCourse(
            title: title,
            description: $"Офлайн курс «{title}»",
            durationHours: rnd.Next(20, 120),
            price: rnd.Next(1000, 15_000),
            location: _locations[rnd.Next(_locations.Length)],
            schedule: _schedules[rnd.Next(_schedules.Length)],
            roomNumber: rnd.Next(100, 600));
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
