using Dapper;
using Microsoft.Data.Sqlite;

namespace Milestone04_Database.Data;

// Knows where the database is and how to open a connection to it.
public class Database
{
    private readonly string _connectionString;

    public Database(string connectionString)
    {
        _connectionString = connectionString;
    }

    public SqliteConnection CreateConnection()
    {
        // Dapper opens and closes the connection for us when we run a query.
        return new SqliteConnection(_connectionString);
    }

    // Creates the tables if they do not exist yet, using the SQL from schema.sql.
    public void Initialize(string schemaFilePath)
    {
        string sql = File.ReadAllText(schemaFilePath);

        using SqliteConnection connection = CreateConnection();
        connection.Execute(sql);
    }
}
