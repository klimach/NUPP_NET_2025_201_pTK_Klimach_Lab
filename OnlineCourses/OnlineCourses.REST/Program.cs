using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineCourses.Infrastructure;
using OnlineCourses.Infrastructure.Models;
using OnlineCourses.Infrastructure.Repositories;
using OnlineCourses.Infrastructure.Services;
using OnlineCourses.REST;

var builder = WebApplication.CreateBuilder(args);

// ---------- DbContext (SQLite, файл із лаб.3) ----------
var connectionString = builder.Configuration.GetConnectionString("Default")
                       ?? $"Data Source={OnlineCoursesContext.DefaultDatabasePath}";

builder.Services.AddDbContext<OnlineCoursesContext>(opts => opts.UseSqlite(connectionString));

// ---------- ASP.NET Core Identity з API endpoints (Bearer токени) + ролі ----------
builder.Services
    .AddIdentityApiEndpoints<ApplicationUser>(options =>
    {
        options.Password.RequiredLength = 8;
        options.User.RequireUniqueEmail = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<OnlineCoursesContext>();

builder.Services.AddAuthorization();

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
    opts.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "Opaque",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Вставте токен, отриманий з POST /api/auth/login"
    });
    opts.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Гарантуємо актуальну схему БД при старті + seed ролей та admin-користувача
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OnlineCoursesContext>();
    db.Database.Migrate();
    await IdentitySeeder.SeedAsync(scope.ServiceProvider);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// Виставляємо вбудовані Identity ендпоінти під /api/auth
// (POST /api/auth/register, /api/auth/login, /api/auth/refresh, …)
app.MapGroup("/api/auth").MapIdentityApi<ApplicationUser>();

app.MapControllers();

app.Run();
