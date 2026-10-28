using Milestone03_LayeredConsole.Data;
using Milestone03_LayeredConsole.Presentation;
using Milestone03_LayeredConsole.Services;

// Milestone 03 - Layered Multi-user Console Application
// Program.cs only builds the layers and connects them:
//   Presentation (ConsoleApp) -> Services (AuthService, TaskService) -> Data (repositories)

IUserRepository userRepository = new JsonUserRepository("users.json");
ITaskRepository taskRepository = new JsonTaskRepository("tasks.json");

AuthService authService = new AuthService(userRepository);
TaskService taskService = new TaskService(taskRepository, authService);

ConsoleApp app = new ConsoleApp(authService, taskService);
app.Run();
