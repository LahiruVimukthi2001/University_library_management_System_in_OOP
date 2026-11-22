using MySqlConnector;
namespace UniversityLibrarySystem.Database;

public class DatabaseConnection
{
    private readonly string connectionString =
        "Server=localhost;" +
        "Port=3306;" +
        "Database=university_library;" +
        "User ID=root;" +
        "Password=;";

    public MySqlConnection GetConnection()
    {
        return new MySqlConnection(connectionString);
    }
}
