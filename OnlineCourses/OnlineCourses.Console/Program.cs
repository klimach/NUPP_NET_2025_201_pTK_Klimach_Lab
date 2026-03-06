using OnlineCourses.Common.Entities;
using OnlineCourses.Common.Extensions;
using OnlineCourses.Common.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

PrintHeader("OnlineCourses — Демонстрація системи");

// ============================================================
// 1. Створення курсів
// ============================================================
PrintSection("1. Створення курсів");

var onlineCourse = new OnlineCourse(
    title: "C# для початківців",
    description: "Повний курс з основ C# та ООП",
    durationHours: 60,
    price: 1500m,
    platform: "Udemy",
    videoLessonsCount: 120,
    hasCertificate: true);

var offlineCourse = new OfflineCourse(
    title: "Алгоритми та структури даних",
    description: "Очний курс з алгоритмів",
    durationHours: 40,
    price: 3000m,
    location: "НУПП, корпус А",
    schedule: "Щосереди 18:00–20:00",
    roomNumber: 305);

Console.WriteLine($"Онлайн-курс: {onlineCourse.GetCourseInfo()}");
Console.WriteLine($"Офлайн-курс: {offlineCourse.GetCourseInfo()}");
Console.WriteLine($"Всього курсів створено: {Course.GetTotalCount()}");

onlineCourse.StartLearning();
offlineCourse.OpenClassroom();

// ============================================================
// 2. Створення студентів
// ============================================================
PrintSection("2. Створення студентів");

var student1 = new Student("Олексій", "Петренко", "o.petrenko@example.com", 21);
var student2 = new Student("Марія", "Коваленко", "m.kovalenko@example.com", 17);

Console.WriteLine($"Студент 1: {student1}");
Console.WriteLine($"Студент 2: {student2}");
Console.WriteLine($"Олексій повнолітній? {Student.IsAdult(student1.Age)}");
Console.WriteLine($"Марія повнолітня?  {Student.IsAdult(student2.Age)}");

// ============================================================
// 3. Додавання у CRUD сервіси
// ============================================================
PrintSection("3. Додавання у CRUD сервіси");

var courseService = new CrudService<Course>();
courseService.Create(onlineCourse);
courseService.Create(offlineCourse);

var studentService = new CrudService<Student>();
studentService.Create(student1);
studentService.Create(student2);

Console.WriteLine("Курси та студентів успішно додано до сервісів.");

// ============================================================
// 4. Вивід усіх курсів
// ============================================================
PrintSection("4. Всі курси");

foreach (var course in courseService.ReadAll())
    Console.WriteLine($"  * {course.GetCourseInfo()}");

// ============================================================
// 5. Вивід усіх студентів
// ============================================================
PrintSection("5. Всі студенти");

foreach (var s in studentService.ReadAll())
    Console.WriteLine($"  * {s}");

// ============================================================
// 6. Пошук курсу за Id
// ============================================================
PrintSection("6. Пошук курсу за Id");

var foundCourse = courseService.Read(onlineCourse.Id);
Console.WriteLine($"Знайдено: {foundCourse.GetCourseInfo()}");

// ============================================================
// 7. Оновлення студента
// ============================================================
PrintSection("7. Оновлення студента");

student1.Email = "updated.petrenko@example.com";
student1.Age = 22;
studentService.Update(student1);
Console.WriteLine($"Оновлено: {studentService.Read(student1.Id)}");

// ============================================================
// 8-9. Enrollment та подія
// ============================================================
PrintSection("8-9. Запис на курс та подія");

var enrollment = new Enrollment
{
    StudentId = student1.Id,
    CourseId = onlineCourse.Id
};

// підписка на подію
enrollment.OnEnrollmentChanged += msg =>
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"[ПОДІЯ] {msg}");
    Console.ResetColor();
};

Console.WriteLine($"Запис створено: {enrollment}");

// оновлення прогресу — викликає подію
enrollment.UpdateProgress(35);
Console.WriteLine($"Після оновлення: {enrollment}");

var enrollmentService = new CrudService<Enrollment>();
enrollmentService.Create(enrollment);

// ============================================================
// 10. Видалення об'єкта
// ============================================================
PrintSection("10. Видалення студента 2");

studentService.Remove(student2);
Console.WriteLine($"Видалено: {student2.GetFullName()}");
Console.WriteLine($"Залишилось студентів: {studentService.ReadAll().Count()}");

// ============================================================
// Extension методи
// ============================================================
PrintSection("11. Extension методи");

Console.WriteLine(student1.GetShortInfo());
Console.WriteLine($"Студент повнолітній? {student1.IsAdultStudent()}");

// ============================================================
// 12-14. Save / Load
// ============================================================
PrintSection("12-14. Збереження та завантаження з JSON");

var studentsFile = "students.json";
var coursesFile = "courses.json";

studentService.Save(studentsFile);
courseService.Save(coursesFile);
Console.WriteLine($"Збережено студентів у {studentsFile}");
Console.WriteLine($"Збережено курси у {coursesFile}");

var newStudentService = new CrudService<Student>();
newStudentService.Load(studentsFile);

Console.WriteLine("\nПісля Load() — студенти з файлу:");
foreach (var s in newStudentService.ReadAll())
    Console.WriteLine($"  * {s}");

var newCourseService = new CrudService<Course>();
newCourseService.Load(coursesFile);

Console.WriteLine("\nПісля Load() — курси з файлу:");
foreach (var c in newCourseService.ReadAll())
    Console.WriteLine($"  * {c}");

PrintHeader("Демонстрацію завершено успішно!");

// ============================================================
// Допоміжні методи
// ============================================================
static void PrintHeader(string text)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("=============================================");
    Console.WriteLine($"  {text}");
    Console.WriteLine("=============================================");
    Console.ResetColor();
}

static void PrintSection(string title)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"--- {title} ---");
    Console.ResetColor();
}
