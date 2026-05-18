using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineCourses.Infrastructure.Models;

namespace OnlineCourses.Infrastructure;

public class OnlineCoursesContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<CourseModel> Courses => Set<CourseModel>();
    public DbSet<OnlineCourseModel> OnlineCourses => Set<OnlineCourseModel>();
    public DbSet<OfflineCourseModel> OfflineCourses => Set<OfflineCourseModel>();
    public DbSet<StudentModel> Students => Set<StudentModel>();
    public DbSet<StudentProfileModel> StudentProfiles => Set<StudentProfileModel>();
    public DbSet<InstructorModel> Instructors => Set<InstructorModel>();
    public DbSet<EnrollmentModel> Enrollments => Set<EnrollmentModel>();

    public OnlineCoursesContext()
    {
    }

    public OnlineCoursesContext(DbContextOptions<OnlineCoursesContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite($"Data Source={DefaultDatabasePath}");
        }
    }

    public static string DefaultDatabasePath
    {
        get
        {
            var baseDir = AppContext.BaseDirectory;
            return Path.Combine(baseDir, "onlinecourses.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ASP.NET Core Identity таблиці (AspNetUsers, AspNetRoles тощо)
        base.OnModelCreating(modelBuilder);

        // ------------------------------------------------------------
        // Table-per-Type (TPT) inheritance: Course -> OnlineCourse / OfflineCourse
        // ------------------------------------------------------------
        modelBuilder.Entity<CourseModel>(b =>
        {
            b.ToTable("Courses");
            b.HasKey(c => c.Id);
            b.Property(c => c.Title).IsRequired().HasMaxLength(200);
            b.Property(c => c.Description).HasMaxLength(2000);
            b.Property(c => c.Price).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<OnlineCourseModel>(b =>
        {
            b.ToTable("OnlineCourses");
            b.Property(c => c.Platform).HasMaxLength(100);
        });

        modelBuilder.Entity<OfflineCourseModel>(b =>
        {
            b.ToTable("OfflineCourses");
            b.Property(c => c.Location).HasMaxLength(200);
            b.Property(c => c.Schedule).HasMaxLength(200);
        });

        // ------------------------------------------------------------
        // 1-to-many: Instructor -> Courses
        // ------------------------------------------------------------
        modelBuilder.Entity<InstructorModel>(b =>
        {
            b.ToTable("Instructors");
            b.HasKey(i => i.Id);
            b.Property(i => i.FullName).IsRequired().HasMaxLength(200);
            b.Property(i => i.Email).HasMaxLength(200);

            b.HasMany(i => i.Courses)
             .WithOne(c => c.Instructor!)
             .HasForeignKey(c => c.InstructorId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ------------------------------------------------------------
        // Student
        // ------------------------------------------------------------
        modelBuilder.Entity<StudentModel>(b =>
        {
            b.ToTable("Students");
            b.HasKey(s => s.Id);
            b.Property(s => s.FirstName).IsRequired().HasMaxLength(100);
            b.Property(s => s.LastName).IsRequired().HasMaxLength(100);
            b.Property(s => s.Email).IsRequired().HasMaxLength(200);
            b.HasIndex(s => s.Email).IsUnique();
        });

        // ------------------------------------------------------------
        // 1-to-1: Student <-> StudentProfile
        // ------------------------------------------------------------
        modelBuilder.Entity<StudentProfileModel>(b =>
        {
            b.ToTable("StudentProfiles");
            b.HasKey(p => p.Id);
            b.Property(p => p.Bio).HasMaxLength(1000);
            b.Property(p => p.AvatarUrl).HasMaxLength(500);

            b.HasOne(p => p.Student)
             .WithOne(s => s.Profile!)
             .HasForeignKey<StudentProfileModel>(p => p.StudentId)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(p => p.StudentId).IsUnique();
        });

        // ------------------------------------------------------------
        // Many-to-many: Student <-> Course via Enrollment (join entity with payload)
        // ------------------------------------------------------------
        modelBuilder.Entity<EnrollmentModel>(b =>
        {
            b.ToTable("Enrollments");
            b.HasKey(e => e.Id);
            b.Property(e => e.EnrollmentDate).IsRequired();

            b.HasOne(e => e.Student)
             .WithMany(s => s.Enrollments)
             .HasForeignKey(e => e.StudentId)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(e => e.Course)
             .WithMany(c => c.Enrollments)
             .HasForeignKey(e => e.CourseId)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique();
        });
    }
}
