using Microsoft.Data.Sqlite;

class KreditkortApp
{
    public static int Main(string[] args)
    {
        SqliteConnection connection;
        connection = new SqliteConnection("Data Source=database.sqlite");
        connection.Open();
        return 0;
    }
}