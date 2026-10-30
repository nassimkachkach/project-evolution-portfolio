using Milestone04_Database.Data;
using Milestone04_Database.Presentation;
using Milestone04_Database.Services;

// Milestone 04 - Database Application
// Same layers as Milestone 03. Only the data layer changed:
// the JSON repositories were replaced with Dapper repositories that use a SQLite database.

Database database = new Database("Data Source=tasktracker.db;Foreign Keys=True");
database.Initialize(Path.Combine(AppContext.BaseDirectory, "Sql", "schema.sql"));

IUserRepository userRepository = new DapperUserRepository(database);
ITaskRepository taskRepository = new DapperTaskRepository(database);
ReportRepository reportRepository = new ReportRepository(database);

AuthService authService = new AuthService(userRepository);
TaskService taskService = new TaskService(taskRepository, authService);

ConsoleApp app = new ConsoleApp(authService, taskService, reportRepository);
app.Run();
