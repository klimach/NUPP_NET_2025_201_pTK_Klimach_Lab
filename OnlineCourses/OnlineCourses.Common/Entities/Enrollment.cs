using OnlineCourses.Common.Delegates;
using OnlineCourses.Common.Interfaces;

namespace OnlineCourses.Common.Entities;

public class Enrollment : IEntity
{
    // подія
    public event EnrollmentNotification? OnEnrollmentChanged;

    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public Guid CourseId { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public int ProgressPercent { get; set; }

    // конструктор без параметрів
    public Enrollment()
    {
        Id = Guid.NewGuid();
        EnrollmentDate = DateTime.Now;
    }

    // конструктор з параметрами
    public Enrollment(Guid studentId, Guid courseId) : this()
    {
        StudentId = studentId;
        CourseId = courseId;

        OnEnrollmentChanged?.Invoke($"Студент {StudentId} записався на курс {CourseId} о {EnrollmentDate:g}");
    }

    public static Enrollment CreateNew()
    {
        var rnd = Random.Shared;
        var enrollment = new Enrollment(Guid.NewGuid(), Guid.NewGuid());
        enrollment.ProgressPercent = rnd.Next(0, 101);
        return enrollment;
    }

    public void UpdateProgress(int progress)
    {
        if (progress < 0 || progress > 100)
            throw new ArgumentOutOfRangeException(nameof(progress), "Прогрес має бути від 0 до 100.");

        ProgressPercent = progress;
        OnEnrollmentChanged?.Invoke($"Прогрес оновлено до {ProgressPercent}% для запису {Id}");
    }

    public override string ToString()
    {
        return $"Id={Id}, СтудентId={StudentId}, КурсId={CourseId}, Дата={EnrollmentDate:d}, Прогрес={ProgressPercent}%";
    }
}
