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

        List<(string first, string last)> names = new();

        // Ladda in namn
        {
            var lines = File.ReadLines("names.csv").ToList();
            for (int i = 1; i < lines.Count; i++)
            {
                var line = lines[i];
                var parts = line.Split(',');
                string firstName = parts[0];
                string lastName = parts[1];
                names.Add((firstName, lastName));
            }
        }

        int numPeople = 1000000;
        Console.WriteLine($"{numPeople} användare läggs in i databasen...");
        var creationTimer = new Stopwatch();

        // Skapa användare och lägg in i databasen
        {
            Random random = new Random();

            var genName = () =>
            {
                int firstNameIndex = random.Next(0, names.Count - 1);
                int lastNameIndex = random.Next(0, names.Count - 1);
                string firstName = names[firstNameIndex].first;
                string lastName = names[lastNameIndex].last;
                string name = $"{firstName} {lastName}";
                return name;
            };

            using var transaction = connection.BeginTransaction();

            using var userInsert = connection.CreateCommand();
            userInsert.CommandText = @"
                INSERT INTO user(name)
                VALUES (@user_name);";

            var nameParam = userInsert.CreateParameter();
            nameParam.ParameterName = "@user_name";
            userInsert.Parameters.Add(nameParam);

            creationTimer.Start();
            for (int i = 0; i < numPeople; i++)
            {
                nameParam.Value = genName();
                userInsert.ExecuteNonQuery();
            }
            creationTimer.Stop();
        }
        var creationTime = creationTimer.Elapsed;
        double creationTimeSeconds = creationTime.TotalMilliseconds / 1000.0;

        Console.WriteLine($"Det tog {creationTimeSeconds.ToString("F")}s");

        return 0;
    }
}