-- Task Tracker database schema (SQLite)
-- Two tables with a one-to-many relationship:
-- one user can have many tasks, every task belongs to exactly one user.

CREATE TABLE IF NOT EXISTS Users (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Username     TEXT    NOT NULL UNIQUE COLLATE NOCASE,
    PasswordHash TEXT    NOT NULL,
    CreatedAt    TEXT    NOT NULL
);

CREATE TABLE IF NOT EXISTS Tasks (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId      INTEGER NOT NULL,
    Title       TEXT    NOT NULL,
    Description TEXT    NOT NULL DEFAULT '',
    Priority    INTEGER NOT NULL CHECK (Priority BETWEEN 1 AND 3),  -- 1 Low, 2 Medium, 3 High
    IsDone      INTEGER NOT NULL DEFAULT 0,                          -- 0 = false, 1 = true
    CreatedAt   TEXT    NOT NULL,

    -- The relationship: Tasks.UserId points to Users.Id.
    -- When a user is deleted, their tasks are deleted too.
    FOREIGN KEY (UserId) REFERENCES Users (Id) ON DELETE CASCADE
);

-- Makes "all tasks of one user" queries fast.
CREATE INDEX IF NOT EXISTS IX_Tasks_UserId ON Tasks (UserId);
