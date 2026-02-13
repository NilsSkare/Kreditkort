using Microsoft.Data.Sqlite;
using System.Diagnostics;
class KreditkortApp
{
    public static int Main(string[] args)
    {
        SqliteConnection connection;
        connection = new SqliteConnection("Data Source=database.sqlite");
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = @"DROP TABLE IF EXISTS user";
        command.ExecuteNonQuery();

        command.CommandText = @"
            CREATE TABLE user(
                id INTEGER PRIMARY KEY,
                name TEXT NOT NULL CHECK(LENGTH(name) > 0)
            );";
        command.ExecuteNonQuery();

        int numPeople = 10000;
        Console.WriteLine($"{numPeople} användare läggs in i databasen...");
        var creationTimer = new Stopwatch();
        creationTimer.Start();
        for (int i = 0; i < numPeople; i++)
        {
            using var aslkdjasd = connection.CreateCommand();
            aslkdjasd.CommandText = @"
                INSERT INTO user(name)
                VALUES (@user_name);";
            aslkdjasd.Parameters.AddWithValue("@user_name", "hallå");
            aslkdjasd.ExecuteNonQuery();
        }
        creationTimer.Stop();
        var creationTime = creationTimer.Elapsed;
        double creationTimeSeconds = creationTime.TotalMilliseconds / 1000.0;

        Console.WriteLine($"Det tog {creationTimeSeconds.ToString("F")}s");

        return 0;
    }
}