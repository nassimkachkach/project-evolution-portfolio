using System.Text.Json.Serialization;
using Milestone05_WebAPI.Data;
using Milestone05_WebAPI.Models;
using Milestone05_WebAPI.Services;

// Milestone 05 - Basic Web API
// The same database and repositories as Milestone 04,
// but now the application is used over HTTP instead of a console menu.

var builder = WebApplication.CreateBuilder(args);

// 1. Register our classes for dependency injection.
string connectionString = builder.Configuration.GetConnectionString("TaskTracker")!;
builder.Services.AddSingleton(new Database(connectionString));
builder.Services.AddScoped<IUserRepository, DapperUserRepository>();
builder.Services.AddScoped<ITaskRepository, DapperTaskRepository>();

// 2. Controllers. Enums are sent as text ("High") instead of numbers.
builder.Services
    .AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// 3. Swagger / OpenAPI: documentation and a test page for the endpoints.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Create the tables and a demo user (id 1) the first time the API starts.
Database database = app.Services.GetRequiredService<Database>();
database.Initialize(Path.Combine(AppContext.BaseDirectory, "Sql", "schema.sql"));

using (IServiceScope scope = app.Services.CreateScope())
{
    IUserRepository users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
    if (users.GetByUsername("demo") == null)
    {
        users.Add(new User
        {
            Username = "demo",
            PasswordHash = PasswordHasher.Hash("demo123"),
            CreatedAt = DateTime.Now
        });
    }
}

// Swagger UI is available at /swagger
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
