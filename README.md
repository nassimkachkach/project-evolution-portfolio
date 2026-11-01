# Task Tracker - Project Evolution Portfolio

**Author:** Nassim

## Project idea

**Task Tracker** is a personal to-do list. A user can add tasks, list them, search them,
mark them as done and delete them.

During the semester I kept the same idea and rebuilt it five times. Each time I used
something new I had learned: from a single `Program.cs` with a `List<string>`, to classes,
then a layered multi-user application, then a real SQL database, and finally a Web API.

```
project-evolution-portfolio/
├── TaskTracker.slnx                  <- one solution with all milestones
├── Milestone01_BasicConsole/         <- variables, loops, methods, List, JSON file
├── Milestone02_OOP/                  <- classes, encapsulation, constructors, enum
├── Milestone03_LayeredConsole/       <- layers, validation, users, login, owner data
├── Milestone04_Database/             <- SQLite, SQL tables, Dapper, relationship
├── Milestone05_WebAPI/               <- ASP.NET Core Web API, DTOs, Swagger
└── README.md
```

## Requirements

- [.NET SDK 10](https://dotnet.microsoft.com/download) (the projects target `net10.0`)
- No database server is needed. Milestones 04 and 05 use **SQLite**, which stores the
  whole database in one file that is created automatically.

You can open `TaskTracker.slnx` in Visual Studio 2022 (17.14+) / VS Code, or use the commands below.

---

## Milestone 01 - Basic Console Application

**Folder:** `Milestone01_BasicConsole` - everything is in `Program.cs`.

**What it demonstrates**

| Concept | Where |
|---|---|
| Console menu | `while` loop + `switch` on the user's choice |
| Variables and basic types | `string`, `int`, `bool running` |
| Conditions | `if` checks for empty title and invalid numbers |
| Loops | `while` for the menu, `for` to print and search |
| Methods | `AddTask`, `ListTasks`, `FindTask`, `DeleteTask`, `LoadTasks`, `SaveTasks` |
| Collections | `List<string> tasks` |
| Add / List / Find / Delete | menu options 1-4 |
| JSON persistence | `System.Text.Json` saves the list to `tasks.json` |

**Limitations that led to the next milestone:** a task is only a piece of text.
There is no place for priority, a done flag or a date, and all the code is in one file.

**Run**
```bash
cd Milestone01_BasicConsole
dotnet run
```

---

## Milestone 02 - OOP and Persistence

**Folder:** `Milestone02_OOP`

**What changed from Milestone 01**

- A task is now an **object** of the class `TaskItem` with **properties**:
  `Id`, `Title`, `Priority`, `IsDone`, `CreatedAt`.
- `Priority` is an **enum** (`Low`, `Medium`, `High`).
- **Constructors** make sure a task can never be created with an empty title.
- **Encapsulation:** properties have `private set`. Code outside the class can only change
  a task through methods like `MarkAsDone()`. The list of tasks in `TaskManager` is `private`
  and is only exposed as `IReadOnlyList`.
- **Separation of jobs:** `TaskManager` holds the rules, `JsonTaskStorage` only reads and
  writes the JSON file, and `Program.cs` only talks to the user.
- New feature: **mark task as done**. Find now searches objects with LINQ.

**Why:** the domain model is clearer, and adding new task fields no longer means
changing string handling everywhere.

**Run**
```bash
cd Milestone02_OOP
dotnet run
```

---

## Milestone 03 - Layered Multi-user Console Application

**Folder:** `Milestone03_LayeredConsole`

**What changed from Milestone 02**

The code is split into **layers**. Each layer only talks to the layer below it:

```
Presentation  (Presentation/ConsoleApp.cs)       - menus, input, output
     |
Services      (Services/AuthService.cs,           - business rules and validation
               Services/TaskService.cs)
     |
Data          (Data/ITaskRepository.cs,           - reading / saving data
               Data/JsonTaskRepository.cs, ...)
     |
Models        (Models/TaskItem.cs, User.cs)       - plain data classes
```

- **Users:** a new `User` model. Passwords are saved only as a SHA-256 hash (`PasswordHasher`).
- **Register / Login / Logout** in `AuthService`.
- **Current user:** `AuthService.CurrentUser` remembers who is logged in. The menu changes
  depending on whether someone is logged in.
- **Owner-specific data:** every task has a `UserId`. `TaskService` only returns and changes
  tasks of the current user. If Bob tries to delete Alice's task, he gets "Task was not found".
- **Validation rules** live in the service layer and throw a `ValidationException`, which the
  presentation layer shows as an error message:
  - username 3-20 letters or digits, must be unique
  - password at least 6 characters
  - task title 3-100 characters, description max 500 characters, valid priority
- **Repository interfaces** (`ITaskRepository`, `IUserRepository`). The services depend on the
  interface, not on JSON. This makes the next milestone possible.

**Why:** the application became too big for one class, and multiple users need rules about
who can see what. Layers make each part smaller and easier to change.

**Run**
```bash
cd Milestone03_LayeredConsole
dotnet run
```
Data is saved in `users.json` and `tasks.json`.

---

## Milestone 04 - Database Application

**Folder:** `Milestone04_Database`

**What changed from Milestone 03**

Only the **data layer** was replaced. Models, services and the console menu are the same
(plus a new statistics menu option). This shows why the repository interfaces were useful.

| Milestone 03 | Milestone 04 |
|---|---|
| `JsonUserRepository` | `DapperUserRepository` |
| `JsonTaskRepository` | `DapperTaskRepository` |
| `users.json`, `tasks.json` | `tasktracker.db` (SQLite) |
| ids calculated with `Max() + 1` | `INTEGER PRIMARY KEY AUTOINCREMENT` |
| uniqueness checked in C# only | also `UNIQUE` constraint in the table |

**Database concepts added**

- **Relational database:** SQLite, tables created from `Sql/schema.sql` at startup.
- **Tables:** `Users` and `Tasks`.
- **Relationship (one-to-many):** `Tasks.UserId` is a **foreign key** to `Users.Id`
  (`ON DELETE CASCADE`). One user has many tasks.
- **Constraints:** `PRIMARY KEY`, `NOT NULL`, `UNIQUE`, `CHECK (Priority BETWEEN 1 AND 3)`, `DEFAULT`.
- **Index** on `Tasks(UserId)` because tasks are always loaded per user.
- **Dapper:** runs SQL and maps rows to C# objects (`Query<TaskItem>`, `Execute`, `ExecuteScalar`).
- **Parameters** (`@UserId`, `@Title`) are used everywhere, never string concatenation,
  to protect against SQL injection.
- **SQL queries used by the application:** `SELECT ... WHERE ... ORDER BY`, `INSERT`,
  `UPDATE`, `DELETE`, `last_insert_rowid()`, and a report with `LEFT JOIN` + `GROUP BY`
  (`Data/ReportRepository.cs`, menu option "Statistics").
- `Sql/queries.sql` contains all these queries with comments so they can be tried by hand.

**Database diagram**

```
Users                         Tasks
-----------------             ------------------------
Id (PK)          1 ───────< *  Id (PK)
Username (UNIQUE)              UserId (FK -> Users.Id)
PasswordHash                   Title
CreatedAt                      Description
                               Priority (1-3)
                               IsDone (0/1)
                               CreatedAt
```

**Why:** JSON files load everything into memory and cannot protect the data with rules.
A database stores related data safely, enforces constraints and can answer questions with SQL.

**Run**
```bash
cd Milestone04_Database
dotnet run
```
The file `tasktracker.db` is created automatically on the first run.

---

## Milestone 05 - Basic Web API

**Folder:** `Milestone05_WebAPI`

**What changed from Milestone 04**

The console menu was replaced with **HTTP endpoints**. The models, `schema.sql` and the
Dapper repositories are reused from Milestone 04.

- **ASP.NET Core Web API** with controllers (`TasksController`, `UsersController`).
- **Dependency injection** in `Program.cs`: the repositories are registered once and
  ASP.NET Core passes them to the controllers.
- **Connection string** moved to `appsettings.json`.
- **DTOs** (`Dtos/`): the API never returns the database models directly.
  For example, `UserDto` does not contain `PasswordHash`.
- **Validation** with Data Annotations on the DTOs (`[Required]`, `[StringLength]`,
  `[Range]`, `[RegularExpression]`, `[EnumDataType]`). `[ApiController]` returns
  **400 Bad Request** automatically when a rule fails. Rules that need the database
  (the user must exist, the username must be unique) are checked in the controller.
- **Swagger / OpenAPI** (Swashbuckle): documentation and a test page at `/swagger`.

**Endpoints**

| Method | URL | Description | Status codes |
|---|---|---|---|
| GET | `/api/tasks` | all tasks (optional `?userId=1`) | 200 |
| GET | `/api/tasks/{id}` | one task | 200, 404 |
| POST | `/api/tasks` | create a task | 201, 400 |
| PUT | `/api/tasks/{id}` | replace a task | 200, 400, 404 |
| PATCH | `/api/tasks/{id}/status` | mark done / not done | 200, 400, 404 |
| DELETE | `/api/tasks/{id}` | delete a task | 204, 404 |
| GET | `/api/users` | all users | 200 |
| GET | `/api/users/{id}` | one user | 200, 404 |
| GET | `/api/users/{id}/tasks` | tasks of one user (the relationship) | 200, 404 |
| POST | `/api/users` | register a user | 201, 400, 409 |

A user `demo` (id 1) is created automatically, so tasks can be added right away.

**Why:** a Web API lets any client (a website, a mobile app, Postman) use the same
backend and database, not only the console.

**Run**
```bash
cd Milestone05_WebAPI
dotnet run
```
Then open **http://localhost:5150/swagger** in the browser.
You can also use `Milestone05_WebAPI.http` to send example requests from Visual Studio / VS Code.

---

## Summary of the evolution

| | M01 | M02 | M03 | M04 | M05 |
|---|---|---|---|---|---|
| Task stored as | `string` | `TaskItem` object | `TaskItem` + `UserId` | table row | table row / DTO |
| Storage | JSON file | JSON file | JSON files | SQLite + Dapper | SQLite + Dapper |
| Structure | one file | classes | layers | layers | controllers + layers |
| Users | - | - | register / login | register / login | `/api/users` |
| Validation | empty check | constructor | service layer | service layer + DB constraints | DTO attributes + 400 |
| Interface | console | console | console | console | HTTP + Swagger |

## Development timeline (10 days)

| Day | Work |
|---|---|
| 1 | Solution created. Basic console menu with add and list. |
| 2 | Find and delete, tasks saved to a JSON file (Milestone 01 done). |
| 3 | Milestone 02: `TaskItem` class, `Priority` enum, `TaskManager`. |
| 4 | `JsonTaskStorage` for persistence, mark as done (Milestone 02 done). |
| 5 | Milestone 03: models, repository interfaces, JSON repositories, services with validation. |
| 6 | Presentation layer: register, login, logout, owner-specific tasks (Milestone 03 done). |
| 7 | Milestone 04: SQLite schema with relationship, Dapper repositories. |
| 8 | Services and menus connected to the database, SQL report and `queries.sql` (Milestone 04 done). |
| 9 | Milestone 05: Web API, task endpoints, DTOs, Swagger. |
| 10 | PATCH endpoint, users endpoints, example requests, final README (Milestone 05 done). |
