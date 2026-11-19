-- Task Tracker - Final Project
-- SQL Server queries for the defense (run them in SSMS, Azure Data Studio
-- or Visual Studio > SQL Server Object Explorer, connected to (localdb)\MSSQLLocalDB).
-- The API runs the same kind of queries through EF Core (Repositories/*.cs).
-- The tables are created by the EF Core migration, NOT by this file.

USE TaskTrackerFinal;
GO

-- 1. Tables, primary keys and foreign keys (the relationships)
SELECT fk.name                              AS ForeignKey,
       OBJECT_NAME(fk.parent_object_id)     AS FromTable,
       OBJECT_NAME(fk.referenced_object_id) AS ToTable,
       fk.delete_referential_action_desc    AS OnDelete
FROM sys.foreign_keys fk;

-- 2. Which migrations were applied
SELECT MigrationId, ProductVersion FROM __EFMigrationsHistory;

-- 3. Passwords are stored only as PBKDF2 hashes ("iterations.salt.hash")
SELECT Id, Username, Role, LEFT(PasswordHash, 40) + '...' AS PasswordHashStart
FROM Users;

-- 4. FILTERING: alice's open High priority tasks, nearest due date first
SELECT t.Id, t.Title, t.DueDate
FROM Tasks t
INNER JOIN Users u ON u.Id = t.UserId
WHERE u.Username = 'alice'
  AND t.IsDone = 0
  AND t.Priority = 3            -- 1 Low, 2 Medium, 3 High
ORDER BY t.DueDate;

-- 5. SEARCH: LIKE in title or description (what ?search= does)
SELECT Id, Title, Description
FROM Tasks
WHERE Title LIKE '%project%' OR Description LIKE '%project%';

-- 6. JOIN: every task with its owner and its category (LEFT JOIN keeps tasks without a category)
SELECT t.Id, u.Username AS Owner, COALESCE(c.Name, '(no category)') AS Category, t.Title, t.IsDone
FROM Tasks t
INNER JOIN Users u      ON u.Id = t.UserId
LEFT  JOIN Categories c ON c.Id = t.CategoryId
ORDER BY u.Username, Category, t.Title;

-- 7. AGGREGATION: tasks per user (same numbers as GET /api/reports/users)
SELECT u.Username,
       COUNT(t.Id)                                                    AS TotalTasks,
       SUM(CASE WHEN t.IsDone = 1 THEN 1 ELSE 0 END)                  AS DoneTasks,
       SUM(CASE WHEN t.IsDone = 0 AND t.DueDate < CAST(GETDATE() AS date)
                THEN 1 ELSE 0 END)                                    AS OverdueTasks
FROM Users u
LEFT JOIN Tasks t ON t.UserId = u.Id
GROUP BY u.Id, u.Username
ORDER BY u.Username;

-- 8. AGGREGATION + JOIN: alice's tasks per category (same as "byCategory" in GET /api/reports/my-summary)
SELECT COALESCE(c.Name, '(no category)')              AS Category,
       COUNT(*)                                      AS TotalTasks,
       SUM(CASE WHEN t.IsDone = 1 THEN 1 ELSE 0 END) AS DoneTasks
FROM Tasks t
LEFT JOIN Categories c ON c.Id = t.CategoryId
WHERE t.UserId = (SELECT Id FROM Users WHERE Username = 'alice')
GROUP BY c.Name
ORDER BY TotalTasks DESC;

-- 9. HAVING: categories with more than 2 tasks
SELECT c.Name, u.Username, COUNT(t.Id) AS TaskCount
FROM Categories c
INNER JOIN Users u ON u.Id = c.UserId
LEFT  JOIN Tasks t ON t.CategoryId = c.Id
GROUP BY c.Id, c.Name, u.Username
HAVING COUNT(t.Id) > 2;

-- 10. PAGINATION: page 2 with 3 tasks per page (what ?page=2&pageSize=3 does)
SELECT Id, Title, CreatedAt
FROM Tasks
WHERE UserId = (SELECT Id FROM Users WHERE Username = 'alice')
ORDER BY CreatedAt DESC, Id
OFFSET 3 ROWS FETCH NEXT 3 ROWS ONLY;
