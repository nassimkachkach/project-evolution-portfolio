# Task Tracker - Project Evolution Portfolio

**Author:** Nassim

## Project idea

**Task Tracker** is a personal to-do list. A user can add tasks, list them, search them,
mark them as done and delete them.

During the semester I kept the same idea and rebuilt it five times. Each time I used
something new I had learned: from a single `Program.cs` with a `List<string>`, to classes,
then a layered multi-user application, then a real SQL database, and then a Web API.
The **Final Project** puts it all together: EF Core on SQL Server, JWT authentication,
ownership rules and a clean layered architecture.

```
project-evolution-portfolio/
├── TaskTracker.slnx                  <- one solution with all milestones
├── Milestone01_BasicConsole/         <- variables, loops, methods, List, JSON file
├── Milestone02_OOP/                  <- classes, encapsulation, constructors, enum
├── Milestone03_LayeredConsole/       <- layers, validation, users, login, owner data
├── Milestone04_Database/             <- SQLite, SQL tables, Dapper, relationship
├── Milestone05_WebAPI/               <- ASP.NET Core Web API, DTOs, Swagger
├── FinalProject/                     <- EF Core + SQL Server, JWT, services, ownership
├── FinalProject.Tests/               <- xUnit tests for the service layer
├── dotnet-tools.json                 <- dotnet-ef tool (for migrations)
└── README.md
```

## Requirements

- [.NET SDK 10](https://dotnet.microsoft.com/download) (the projects target `net10.0`)
- Milestones 04 and 05 use **SQLite**, which stores the whole database in one file
  that is created automatically. No database server is needed for them.
- The **Final Project** uses **SQL Server**. The connection string points to
  **LocalDB** (`(localdb)\MSSQLLocalDB`), which is installed with Visual Studio
  ("ASP.NET and web development" or "Data storage" workload). The database is created
  by the EF Core migration on the first run.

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

## Final Project - Task Tracker API

**Folders:** `FinalProject` (the API) and `FinalProject.Tests` (unit tests)

### What changed from Milestone 05

| Milestone 05 | Final Project | Why |
|---|---|---|
| SQLite + Dapper + `schema.sql` | **SQL Server + Entity Framework Core**, tables made by a **migration** | EF Core writes the SQL for us, the schema is versioned in code |
| 2 tables (`Users`, `Tasks`) | **3 entities**: `User`, `Category`, `TaskItem` | tasks can be grouped; more relationships |
| controllers used the repositories directly | **Controller -> Service -> Repository -> EF Core** | business rules are in one place and can be tested |
| `POST /api/users` with no login | **register + login with a JWT token** | a Web API has no "current user" variable like the console |
| client sends `userId` in the body / query | user id is read **from the token** | nobody can create or read tasks as another user |
| anyone could change any task | **ownership rule**: 403 Forbidden for other users' tasks | private data stays private |
| SHA-256 without salt | **PBKDF2-SHA512, random salt, 210 000 iterations** | hashes can not be cracked quickly or compared |
| validation only with attributes | attributes **+ rules in the services** (due date, own category, unique names) | some rules need the database or "today" |
| errors handled in each controller | **custom exceptions + `GlobalExceptionHandler`** -> ProblemDetails | controllers stay small, every error has the same JSON shape |
| `GET /api/tasks` returns everything | **search, filters, sorting, pagination** | real lists get long |
| - | **reports** with JOIN + GROUP BY, **Admin role** | statistics, roles |
| - | **xUnit tests** | proves the rules work |

### Architecture

```
Client / Swagger / FinalProject.http
        |   HTTP + JSON, "Authorization: Bearer <token>"
        v
Controllers/        AuthController, TasksController, CategoriesController, ReportsController
        |           [Authorize], DTO validation (400), no SQL, no business rules
        v
Services/           AuthService, TaskService, CategoryService, ReportService
        |           business rules, ownership checks (403/404), validation, password hashing, JWT
        v
Repositories/       UserRepository, TaskRepository, CategoryRepository, ReportRepository
        |           the only classes that use the DbContext (LINQ queries)
        v
Data/AppDbContext   Entity Framework Core (model configuration, migrations in Data/Migrations)
        |
        v
SQL Server (LocalDB) database "TaskTrackerFinal"
```

Other folders: `Entities/` (database classes), `Dtos/` (API contracts),
`Exceptions/` (error types + global handler), `Sql/queries.sql` (hand-written SQL for the demo).
Everything is connected with **dependency injection** in `Program.cs`: every class asks for
interfaces in its constructor (`ITaskRepository`, `ICurrentUserService`, ...).

### Database

```
Users                       Categories                    Tasks
-------------------         -------------------           ------------------------------
Id (PK)          1 ──┬──< * Id (PK)          1 ─────────< * Id (PK)
Username (UNIQUE)    │      Name                           Title, Description
PasswordHash         │      UserId (FK -> Users)           Priority (CHECK 1..3)
Role                 │      UNIQUE (UserId, Name)          IsDone, DueDate
CreatedAt            │                                     CreatedAt, CompletedAt
                     └──────────────────────────────────< * UserId (FK -> Users)
                                                           CategoryId (FK -> Categories, NULL)
```

- **One-to-many relationships:** User -> Tasks, User -> Categories, Category -> Tasks.
- `ON DELETE CASCADE` from Users. Category -> Tasks is `NO ACTION`, because SQL Server does
  not allow two cascade paths. When a category is deleted, `CategoryRepository` sets
  `CategoryId = NULL` on its tasks and deletes the category **in one transaction**.
- Indexes: unique `Username`, unique `(UserId, Name)` for categories, `(UserId, IsDone)` for tasks.
- **Migration:** `Data/Migrations/..._InitialCreate.cs`. It is applied automatically at startup
  (`Database.MigrateAsync()`), or by hand with `dotnet dotnet-ef database update --project FinalProject`.
- **Sample data:** `Data/DataSeeder.cs` fills an empty database with 3 users,
  5 categories and 15 tasks (some done, some overdue).
- `Sql/queries.sql`: filtering, search, JOINs, GROUP BY / HAVING, pagination in T-SQL.

### Authentication and authorization

1. `POST /api/auth/register` - the password is hashed with PBKDF2 (`Services/PasswordHasher.cs`).
   The role is always `User`: the request has no role field.
2. `POST /api/auth/login` - checks the hash and returns a **JWT** signed with HMAC-SHA256
   (`Services/TokenService.cs`). The token contains the user id (`sub`), username and role,
   and expires after 60 minutes.
3. The client sends `Authorization: Bearer <token>`. `[Authorize]` returns **401** without a valid token.
4. `CurrentUserService` reads the user id from the token. The services use **only** this id,
   so a user always works with their own data.
5. **Ownership:** `TaskService.GetOwnedTaskAsync` / `CategoryService.GetOwnedCategoryAsync`
   return **404** when the id does not exist and **403** when it belongs to someone else.
6. **Roles:** `GET /api/reports/users` has `[Authorize(Roles = "Admin")]`. A normal user gets **403**.

### Endpoints

| Method | URL | Auth | Description | Status codes |
|---|---|---|---|---|
| POST | `/api/auth/register` | - | create an account | 201, 400, 409 |
| POST | `/api/auth/login` | - | get a JWT token | 200, 400, 401 |
| GET | `/api/auth/me` | user | the current user | 200, 401 |
| GET | `/api/tasks` | user | my tasks: `search`, `isDone`, `priority`, `categoryId`, `overdue`, `sortBy`, `sortDirection`, `page`, `pageSize` | 200, 400, 401 |
| GET | `/api/tasks/{id}` | owner | one task | 200, 401, 403, 404 |
| POST | `/api/tasks` | user | create a task | 201, 400, 401 |
| PUT | `/api/tasks/{id}` | owner | replace a task | 200, 400, 401, 403, 404 |
| PATCH | `/api/tasks/{id}/status` | owner | mark done / not done | 200, 400, 401, 403, 404 |
| DELETE | `/api/tasks/{id}` | owner | delete a task | 204, 401, 403, 404 |
| GET | `/api/categories` | user | my categories with task counts | 200, 401 |
| GET | `/api/categories/{id}` | owner | one category | 200, 401, 403, 404 |
| POST | `/api/categories` | user | create a category | 201, 400, 401, 409 |
| PUT | `/api/categories/{id}` | owner | rename a category | 200, 400, 401, 403, 404, 409 |
| DELETE | `/api/categories/{id}` | owner | delete (tasks are kept) | 204, 401, 403, 404 |
| GET | `/api/reports/my-summary` | user | totals, overdue, per category, per priority | 200, 401 |
| GET | `/api/reports/users` | Admin | task counts for every user | 200, 401, 403 |

Every error answer is a standard **ProblemDetails** JSON (`title`, `status`, `detail`,
and `errors` for validation).

### Validation

- **DTO attributes** (`Dtos/`): `[Required]`, `[StringLength]`, `[Range]`, `[RegularExpression]`,
  `[EnumDataType]`. `[ApiController]` answers **400** automatically.
- **Service rules** (throw `ValidationException` -> 400): title not only spaces, due date not in
  the past, category must be one of *my* categories, password must not contain the username,
  `sortBy` / `sortDirection` must be allowed values.
- **Conflicts** (409): username taken, category name already used.
- **Database constraints** as the last safety net: `NOT NULL`, `UNIQUE`, `CHECK`, foreign keys.

### Run

```bash
cd FinalProject
dotnet run
```

Then open **http://localhost:5160/swagger**.

Sample accounts (local test data from `DataSeeder`): **alice**, **bob** and **admin**,
all with the password `Secret123`. In Swagger: call `POST /api/auth/login`, copy the `token`,
click **Authorize** and paste it.
`FinalProject.http` contains all demo requests in order (Visual Studio or the VS Code REST Client).

To start again with a clean database:

```bash
dotnet tool restore
dotnet dotnet-ef database drop --force --project FinalProject
cd FinalProject && dotnet run      # migration + sample data again
```

Run the tests:

```bash
dotnet test FinalProject.Tests
```

> The JWT key in `appsettings.json` is only for development. In production it would come from
> user secrets or an environment variable (`Jwt__Key`).

### Defense walkthrough

**Before the defense:** reset the database (commands in "Run" above), so `charlie` does not exist
yet and the sample ids are 1-15 again. Then `dotnet run`.

| # | What to show | How |
|---|---|---|
| 1 | The database | SQL Server Object Explorer -> `(localdb)\MSSQLLocalDB` -> `TaskTrackerFinal`: tables, keys, `__EFMigrationsHistory`; run `Sql/queries.sql` |
| 2 | The running API | `dotnet run` -> Swagger at `/swagger` |
| 3 | Registration and login | register `charlie` (201), again (409), wrong password (401), login `alice` (200 + token) |
| 4 | A protected endpoint | `GET /api/auth/me` without token (401), with token (200) |
| 5 | A CRUD operation | `POST` (201) -> `GET` (200) -> `PUT` / `PATCH` (200) -> `DELETE` (204) -> `GET` (404) |
| 6 | Validation | title `"ab"` + priority `7`, due date in the past, bob's category, `sortBy=color` (all 400) |
| 7 | Owner-specific data | login `bob`: his list has only his tasks; `GET /api/tasks/1` (alice's) -> 403; admin report as alice -> 403 |
| 8 | Architecture in code | `TasksController` -> `TaskService.GetOwnedTaskAsync` -> `TaskRepository.GetPageForUserAsync` -> `AppDbContext`; DI in `Program.cs` |
| 9 | Evolution | this README: M01 `List<string>` -> M02 classes -> M03 layers + users -> M04 SQL -> M05 Web API -> Final (table above) |

### Requirements checklist

| Requirement | Where |
|---|---|
| ASP.NET Core Web API | `FinalProject/Program.cs`, `Controllers/` |
| SQL Server + EF Core | `Data/AppDbContext.cs`, connection string in `appsettings.json` |
| EF Core migration | `Data/Migrations/` |
| 3+ entities, relationships | `Entities/User.cs`, `Category.cs`, `TaskItem.cs` |
| Layered architecture | `Controllers/` -> `Services/` -> `Repositories/` -> `Data/` |
| Dependency Injection | `Program.cs` section 2 |
| DTOs | `Dtos/` |
| Validation | DTO attributes + `Services/*Service.cs` |
| HTTP status codes 200/201/204/400/401/403/404 | see the endpoints table, `Exceptions/` |
| Registration, login, secure passwords | `AuthService`, `Pbkdf2PasswordHasher`, `JwtTokenService` |
| Protected endpoints, current user | `[Authorize]`, `CurrentUserService`, `GET /api/auth/me` |
| Ownership rules | `TaskService.GetOwnedTaskAsync`, `CategoryService.GetOwnedCategoryAsync` |
| Filtering, joining, aggregation | `TaskRepository`, `ReportRepository`, `Sql/queries.sql` |
| Bonus | search, filtering, sorting, pagination, roles, tests, reporting endpoint, Swagger with XML comments + JWT button |

---

## Summary of the evolution

| | M01 | M02 | M03 | M04 | M05 | Final |
|---|---|---|---|---|---|---|
| Task stored as | `string` | `TaskItem` object | `TaskItem` + `UserId` | table row | table row / DTO | EF Core entity / DTO |
| Storage | JSON file | JSON file | JSON files | SQLite + Dapper | SQLite + Dapper | SQL Server + EF Core + migration |
| Structure | one file | classes | layers | layers | controllers + layers | controllers -> services -> repositories |
| Users | - | - | register / login | register / login | `/api/users` | register / login with JWT, roles |
| Passwords | - | - | SHA-256 | SHA-256 | SHA-256 | PBKDF2 + salt |
| Owner data | - | - | current user in memory | current user in memory | client sends `userId` | user id from the token, 403 for others |
| Validation | empty check | constructor | service layer | service layer + DB constraints | DTO attributes + 400 | DTO attributes + service rules + DB constraints |
| Interface | console | console | console | console | HTTP + Swagger | HTTP + Swagger with JWT |

## Development timeline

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
| 11 | Final project: EF Core with SQL Server, `Category` entity, first migration. |
| 12 | User repository, `AuthService` with PBKDF2 hashing, register endpoint, global error handling. |
| 13 | JWT login, current user (`/api/auth/me`), protected routes, Swagger "Authorize" button. |
| 14 | Task and category CRUD through the service layer with ownership checks (403/404) and validation. |
| 15 | Search, filters, sorting, pagination, reports, Admin role, sample data seeder. |
| 16 | xUnit tests for the services, ownership rules and password hashing. |
| 17 | SQL queries for the demo, `FinalProject.http` defense requests, README (Final Project done). |
| 18 | NuGet packages updated to patched versions (fixes a security warning on build). |
