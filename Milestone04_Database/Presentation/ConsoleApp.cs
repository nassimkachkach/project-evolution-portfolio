using Milestone04_Database.Data;
using Milestone04_Database.Models;
using Milestone04_Database.Services;

namespace Milestone04_Database.Presentation;

// Presentation layer: only reads input and prints output.
// It does not know about files or rules; it asks the services to do the work.
public class ConsoleApp
{
    private readonly AuthService _auth;
    private readonly TaskService _taskService;
    private readonly ReportRepository _reports;

    public ConsoleApp(AuthService auth, TaskService taskService, ReportRepository reports)
    {
        _auth = auth;
        _taskService = taskService;
        _reports = reports;
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            try
            {
                running = _auth.IsLoggedIn ? UserMenu() : GuestMenu();
            }
            catch (ValidationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        Console.WriteLine("Goodbye!");
    }

    // Menu shown when nobody is logged in. Returns false when the user wants to exit.
    private bool GuestMenu()
    {
        Console.WriteLine();
        Console.WriteLine("===== TASK TRACKER =====");
        Console.WriteLine("1. Register");
        Console.WriteLine("2. Login");
        Console.WriteLine("0. Exit");

        switch (Ask("Choose an option: "))
        {
            case "1":
                User newUser = _auth.Register(Ask("Username: "), Ask("Password: "));
                Console.WriteLine($"User '{newUser.Username}' registered. You can log in now.");
                break;
            case "2":
                User user = _auth.Login(Ask("Username: "), Ask("Password: "));
                Console.WriteLine($"Welcome, {user.Username}!");
                break;
            case "0":
                return false;
            default:
                Console.WriteLine("Unknown option.");
                break;
        }

        return true;
    }

    // Menu shown to the logged in user.
    private bool UserMenu()
    {
        Console.WriteLine();
        Console.WriteLine($"===== TASKS OF {_auth.CurrentUser!.Username.ToUpper()} =====");
        Console.WriteLine("1. Add task");
        Console.WriteLine("2. List my tasks");
        Console.WriteLine("3. Search tasks");
        Console.WriteLine("4. Mark task as done");
        Console.WriteLine("5. Delete task");
        Console.WriteLine("6. Statistics (all users)");
        Console.WriteLine("7. Logout");
        Console.WriteLine("0. Exit");

        switch (Ask("Choose an option: "))
        {
            case "1":
                string title = Ask("Title: ");
                string description = Ask("Description (optional): ");
                Priority priority = (Priority)AskNumber("Priority (1 = Low, 2 = Medium, 3 = High): ");
                TaskItem task = _taskService.Add(title, description, priority);
                Console.WriteLine($"Added: {task}");
                break;
            case "2":
                Print(_taskService.GetMyTasks());
                break;
            case "3":
                Print(_taskService.Search(Ask("Search text: ")));
                break;
            case "4":
                _taskService.MarkAsDone(AskNumber("Task id: "));
                Console.WriteLine("Task completed.");
                break;
            case "5":
                _taskService.Delete(AskNumber("Task id: "));
                Console.WriteLine("Task deleted.");
                break;
            case "6":
                PrintStatistics();
                break;
            case "7":
                _auth.Logout();
                Console.WriteLine("You are logged out.");
                break;
            case "0":
                return false;
            default:
                Console.WriteLine("Unknown option.");
                break;
        }

        return true;
    }

    private static void Print(List<TaskItem> tasks)
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks to show.");
            return;
        }

        foreach (TaskItem task in tasks)
        {
            Console.WriteLine(task);
            if (task.Description != "")
            {
                Console.WriteLine($"      {task.Description}");
            }
        }
    }

    private void PrintStatistics()
    {
        Console.WriteLine($"{"User",-20} {"Tasks",6} {"Done",6}");
        foreach (UserTaskSummary row in _reports.GetTaskSummaryPerUser())
        {
            Console.WriteLine($"{row.Username,-20} {row.TotalTasks,6} {row.DoneTasks,6}");
        }
    }

    private static string Ask(string message)
    {
        Console.Write(message);
        return Console.ReadLine() ?? "";
    }

    private static int AskNumber(string message)
    {
        while (true)
        {
            if (int.TryParse(Ask(message), out int number))
            {
                return number;
            }

            Console.WriteLine("Please enter a number.");
        }
    }
}
