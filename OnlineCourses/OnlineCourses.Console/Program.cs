using Microsoft.EntityFrameworkCore;
using OnlineCourses.Common.Entities;
using OnlineCourses.Common.Examples;
using OnlineCourses.Common.Extensions;
using OnlineCourses.Common.Services;
using OnlineCourses.Infrastructure;
using OnlineCourses.Infrastructure.Models;
using OnlineCourses.Infrastructure.Repositories;
using DbCrud = OnlineCourses.Infrastructure.Services;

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

// ============================================================
// 15. Асинхронний CRUD сервіс + Parallel + CreateNew + статистика
// ============================================================
PrintSection("15. Async CRUD + Parallel: 1000+ студентів");

const int totalToCreate = 1500;
var asyncStudents = new CrudServiceAsync<Student>("students_generated.json");

// паралельне створення з використанням статичного методу CreateNew()
Parallel.For(0, totalToCreate, i =>
{
    var s = Student.CreateNew();
    // CreateAsync — потокобезпечне, чекаємо результат
    asyncStudents.CreateAsync(s).GetAwaiter().GetResult();
});

Console.WriteLine($"Створено елементів у сервісі: {(await asyncStudents.ReadAllAsync()).Count()}");

// Статистика по числових полях (Age) — обчислюється паралельно через PLINQ
var students = (await asyncStudents.ReadAllAsync()).ToList();
int minAge = students.AsParallel().Min(s => s.Age);
int maxAge = students.AsParallel().Max(s => s.Age);
double avgAge = students.AsParallel().Average(s => s.Age);

Console.WriteLine($"Вік студентів: min={minAge}, max={maxAge}, avg={avgAge:F2}");

// Паралельне створення онлайн-курсів і статистика по ціні/тривалості
var asyncCourses = new CrudServiceAsync<OnlineCourse>("courses_generated.json");
Parallel.For(0, 1000, _ =>
{
    var c = OnlineCourse.CreateNew();
    asyncCourses.CreateAsync(c).GetAwaiter().GetResult();
});

var coursesList = (await asyncCourses.ReadAllAsync()).ToList();
Console.WriteLine($"Онлайн-курси: {coursesList.Count}");
Console.WriteLine($"Ціна:        min={coursesList.Min(c => c.Price):C}, " +
                  $"max={coursesList.Max(c => c.Price):C}, " +
                  $"avg={coursesList.Average(c => c.Price):C}");
Console.WriteLine($"Тривалість:  min={coursesList.Min(c => c.DurationHours)} год, " +
                  $"max={coursesList.Max(c => c.DurationHours)} год, " +
                  $"avg={coursesList.Average(c => c.DurationHours):F1} год");
Console.WriteLine($"Відеоуроки:  min={coursesList.Min(c => c.VideoLessonsCount)}, " +
                  $"max={coursesList.Max(c => c.VideoLessonsCount)}, " +
                  $"avg={coursesList.Average(c => c.VideoLessonsCount):F1}");

// Демонстрація IEnumerable<T> — сервіс можна перебирати у foreach
int sampleCount = 0;
foreach (var s in asyncStudents)
{
    if (++sampleCount > 3) break;
    Console.WriteLine($"  foreach over service -> {s.GetFullName()}, вік {s.Age}");
}

// Демонстрація пагінації
PrintSection("16. Пагінація (Async)");
var page1 = await asyncStudents.ReadAllAsync(page: 1, amount: 5);
Console.WriteLine("Сторінка 1 (5 елементів):");
foreach (var s in page1) Console.WriteLine($"  * {s.GetFullName()}, {s.Age} р.");

var page2 = await asyncStudents.ReadAllAsync(page: 2, amount: 5);
Console.WriteLine("Сторінка 2 (5 елементів):");
foreach (var s in page2) Console.WriteLine($"  * {s.GetFullName()}, {s.Age} р.");

// Асинхронне збереження у файл (FilePath передано у конструкторі)
PrintSection("17. SaveAsync у файл");
var saved1 = await asyncStudents.SaveAsync();
var saved2 = await asyncCourses.SaveAsync();
Console.WriteLine($"students_generated.json збережено: {saved1}");
Console.WriteLine($"courses_generated.json  збережено: {saved2}");

// ============================================================
// 18. Примітиви синхронізації
// ============================================================
PrintSection("18. Примітиви синхронізації");

Console.WriteLine($"lock              -> лічильник = {SynchronizationExamples.RunLockExample()}");
Console.WriteLine($"Monitor           -> лічильник = {SynchronizationExamples.RunMonitorExample()}");
Console.WriteLine($"Interlocked       -> лічильник = {SynchronizationExamples.RunInterlockedExample()}");
Console.WriteLine($"Mutex             -> лічильник = {SynchronizationExamples.RunMutexExample()}");

var maxConcurrent = await SynchronizationExamples.RunSemaphoreExampleAsync(parallelTasks: 12, maxConcurrent: 3);
Console.WriteLine($"SemaphoreSlim     -> макс. одночасних потоків спостерігалось = {maxConcurrent} (ліміт 3)");

var aResults = SynchronizationExamples.RunAutoResetEventExample();
Console.WriteLine($"AutoResetEvent    -> прийнято сигналів = {aResults}");

var mResults = SynchronizationExamples.RunManualResetEventExample(waiters: 5);
Console.WriteLine($"ManualResetEvent  -> розблоковано потоків = {mResults}");

var (reads, writes) = SynchronizationExamples.RunReaderWriterLockExample();
Console.WriteLine($"ReaderWriterLock  -> читань = {reads}, записів = {writes}");

// ============================================================
// 19. Lab 3 — EF Core + SQLite: репозиторій + оновлений CRUD
// ============================================================
PrintSection("19. EF Core + SQLite: підготовка БД");

var dbOptions = new DbContextOptionsBuilder<OnlineCoursesContext>()
    .UseSqlite($"Data Source={OnlineCoursesContext.DefaultDatabasePath}")
    .Options;

await using (var db = new OnlineCoursesContext(dbOptions))
{
    // Гарантуємо, що БД існує та схема актуальна
    await db.Database.MigrateAsync();

    // Очищення для повторюваного запуску демо
    db.Enrollments.RemoveRange(db.Enrollments);
    db.OnlineCourses.RemoveRange(db.OnlineCourses);
    db.OfflineCourses.RemoveRange(db.OfflineCourses);
    db.Courses.RemoveRange(db.Courses);
    db.StudentProfiles.RemoveRange(db.StudentProfiles);
    db.Students.RemoveRange(db.Students);
    db.Instructors.RemoveRange(db.Instructors);
    await db.SaveChangesAsync();
}

await using (var db = new OnlineCoursesContext(dbOptions))
{
    // ----- Створення сервісів через репозиторій -----
    var dbCourseService = new DbCrud.CrudServiceAsync<CourseModel>(new EfRepository<CourseModel>(db), db);
    var dbStudentService = new DbCrud.CrudServiceAsync<StudentModel>(new EfRepository<StudentModel>(db), db);
    var dbInstructorService = new DbCrud.CrudServiceAsync<InstructorModel>(new EfRepository<InstructorModel>(db), db);
    var dbEnrollmentService = new DbCrud.CrudServiceAsync<EnrollmentModel>(new EfRepository<EnrollmentModel>(db), db);

    PrintSection("20. Створення інструктора (1:N зв'язок)");
    var instructor = new InstructorModel { FullName = "Сергій Литвин", Email = "lytvyn@nupp.edu.ua" };
    await dbInstructorService.CreateAsync(instructor);
    Console.WriteLine($"Інструктор створений: Id={instructor.Id}, {instructor.FullName}");

    PrintSection("21. Створення курсів (TPT-наслідування, 1:N до Instructor)");
    var onlineCourseDb = new OnlineCourseModel
    {
        Title = "C# для початківців",
        Description = "Повний курс з основ C# та ООП",
        DurationHours = 60,
        Price = 1500m,
        Platform = "Udemy",
        VideoLessonsCount = 120,
        HasCertificate = true,
        InstructorId = instructor.Id
    };
    var offlineCourseDb = new OfflineCourseModel
    {
        Title = "Алгоритми та структури даних",
        Description = "Очний курс з алгоритмів",
        DurationHours = 40,
        Price = 3000m,
        Location = "НУПП, корпус А",
        Schedule = "Щосереди 18:00–20:00",
        RoomNumber = 305,
        InstructorId = instructor.Id
    };

    await dbCourseService.CreateAsync(onlineCourseDb);
    await dbCourseService.CreateAsync(offlineCourseDb);
    Console.WriteLine($"OnlineCourse Id={onlineCourseDb.Id}, OfflineCourse Id={offlineCourseDb.Id}");

    PrintSection("22. Створення студента + Profile (1:1)");
    var studentDb = new StudentModel
    {
        FirstName = "Олексій",
        LastName = "Петренко",
        Email = $"o.petrenko.{Guid.NewGuid():N}@example.com",
        Age = 22,
        Profile = new StudentProfileModel
        {
            Bio = "Студент 3-го курсу, цікавиться .NET та хмарними технологіями.",
            AvatarUrl = "https://example.com/avatar/petrenko.png",
            RegisteredAt = DateTime.UtcNow
        }
    };
    await dbStudentService.CreateAsync(studentDb);
    Console.WriteLine($"Студент створений: Id={studentDb.Id}, ProfileId={studentDb.Profile!.Id}");

    PrintSection("23. Запис студента на курси (N:N через Enrollment)");
    await dbEnrollmentService.CreateAsync(new EnrollmentModel
    {
        StudentId = studentDb.Id,
        CourseId = onlineCourseDb.Id,
        EnrollmentDate = DateTime.UtcNow,
        ProgressPercent = 25
    });
    await dbEnrollmentService.CreateAsync(new EnrollmentModel
    {
        StudentId = studentDb.Id,
        CourseId = offlineCourseDb.Id,
        EnrollmentDate = DateTime.UtcNow,
        ProgressPercent = 0
    });

    PrintSection("24. Зчитування з БД через CRUD сервіс");
    var allCourses = await dbCourseService.ReadAllAsync();
    Console.WriteLine($"Всього курсів у БД: {allCourses.Count()}");

    var readStudent = await dbStudentService.ReadAsync(studentDb.Id);
    Console.WriteLine($"Знайдений студент: {readStudent?.FirstName} {readStudent?.LastName}");

    // ----- Запит з усіма зв'язками через DbContext напряму -----
    var studentWithRelations = await db.Students
        .Include(s => s.Profile)
        .Include(s => s.Enrollments).ThenInclude(e => e.Course).ThenInclude(c => c!.Instructor)
        .FirstAsync(s => s.Id == studentDb.Id);

    Console.WriteLine($"Профіль: {studentWithRelations.Profile?.Bio}");
    Console.WriteLine($"Записів на курси: {studentWithRelations.Enrollments.Count}");
    foreach (var e in studentWithRelations.Enrollments)
        Console.WriteLine($"  * Курс «{e.Course?.Title}», інструктор: {e.Course?.Instructor?.FullName}, прогрес: {e.ProgressPercent}%");

    PrintSection("25. Оновлення та видалення через CRUD сервіс");
    readStudent!.Age = 23;
    await dbStudentService.UpdateAsync(readStudent);
    Console.WriteLine($"Оновлено вік студента: {(await dbStudentService.ReadAsync(studentDb.Id))?.Age}");

    // Демонстрація пагінації по курсах
    var dbPage1 = await dbCourseService.ReadAllAsync(page: 1, amount: 1);
    Console.WriteLine($"Сторінка 1 (по 1 курсу): {dbPage1.Count()} запис(ів)");
}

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
