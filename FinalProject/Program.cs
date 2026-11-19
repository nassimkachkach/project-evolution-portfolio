using System.Text.Json.Serialization;
using FinalProject.Data;
using FinalProject.Exceptions;
using FinalProject.Repositories;
using FinalProject.Services;
using Microsoft.EntityFrameworkCore;

// Final Project - Task Tracker API
// Client/Swagger -> Controllers -> Services -> Repositories -> EF Core -> SQL Server

var builder = WebApplication.CreateBuilder(args);

// 1. Database: EF Core with SQL Server (LocalDB on the development machine).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TaskTracker")));

// 2. Dependency injection: every layer depends on interfaces, ASP.NET Core creates the classes.
//    Scoped = one instance per HTTP request (the same lifetime as the DbContext).
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
builder.Services.AddScoped<IAuthService, AuthService>();

// 3. Error handling: exceptions from the services become ProblemDetails with the right status code.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// 4. Controllers. Enums are sent as text ("High") instead of numbers.
builder.Services
    .AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// 5. Swagger / OpenAPI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Apply the EF Core migrations when the API starts (creates the database the first time).
using (IServiceScope scope = app.Services.CreateScope())
{
    AppDbContext db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

app.UseExceptionHandler();
app.UseStatusCodePages();    // empty error answers (e.g. 404 for an unknown URL) also get a JSON body

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
