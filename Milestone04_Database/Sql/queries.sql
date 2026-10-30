-- Useful SQL queries for the Task Tracker database.
-- The application runs the same queries through Dapper
-- (see Data/DapperUserRepository.cs, Data/DapperTaskRepository.cs, Data/ReportRepository.cs).
-- You can also try them by hand in a tool like "DB Browser for SQLite".

-- 1. Register a user (INSERT)
INSERT INTO Users (Username, PasswordHash, CreatedAt)
VALUES ('alice', 'hash-goes-here', '2026-10-01 10:00:00');

-- 2. Add a task for that user (INSERT with a foreign key)
INSERT INTO Tasks (UserId, Title, Description, Priority, IsDone, CreatedAt)
VALUES (1, 'Finish homework', 'Chapter 5 exercises', 3, 0, '2026-10-01 10:05:00');

-- 3. All tasks of one user, unfinished and important first (SELECT + WHERE + ORDER BY)
SELECT Id, Title, Priority, IsDone
FROM Tasks
WHERE UserId = 1
ORDER BY IsDone, Priority DESC;

-- 4. Search in a user's tasks (LIKE)
SELECT Id, Title
FROM Tasks
WHERE UserId = 1 AND (Title LIKE '%home%' OR Description LIKE '%home%');

-- 5. Mark a task as done (UPDATE)
UPDATE Tasks SET IsDone = 1 WHERE Id = 1;

-- 6. Tasks together with the name of their owner (INNER JOIN)
SELECT t.Id, t.Title, u.Username
FROM Tasks t
INNER JOIN Users u ON u.Id = t.UserId;

-- 7. How many tasks each user has and how many are done (LEFT JOIN + GROUP BY)
SELECT u.Username,
       COUNT(t.Id)                AS TotalTasks,
       COALESCE(SUM(t.IsDone), 0) AS DoneTasks
FROM Users u
LEFT JOIN Tasks t ON t.UserId = u.Id
GROUP BY u.Id, u.Username;

-- 8. Delete a task (DELETE)
DELETE FROM Tasks WHERE Id = 1;
