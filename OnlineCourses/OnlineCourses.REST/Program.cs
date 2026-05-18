using Microsoft.EntityFrameworkCore;
using OnlineCourses.Infrastructure;
using OnlineCourses.Infrastructure.Repositories;
using OnlineCourses.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- DbContext (SQLite, файл із лаб.3) ----------
var connectionString = builder.Configuration.GetConnectionString("Default")
                       ?? $"Data Source={OnlineCoursesContext.DefaultDatabasePath}";

builder.Services.AddDbContext<OnlineCoursesContext>(opts => opts.UseSqlite(connectionString));

// ---------- Репозиторій + дженерік CRUD сервіс (DI) ----------
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddScoped(typeof(ICrudServiceAsync<>), typeof(CrudServiceAsync<>));

// ---------- MVC / Swagger ----------
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opts =>
{
    opts.SwaggerDoc("v1", new() { Title = "OnlineCourses REST API", Version = "v1" });
});

var app = builder.Build();

// Гарантуємо актуальну схему БД при старті
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OnlineCoursesContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
