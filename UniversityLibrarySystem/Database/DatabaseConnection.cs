using MySqlConnector;
namespace UniversityLibrarySystem.Database;

/// <summary>
/// Handle the connection between the University Library Management System and the MySQL database.
/// OOP Concept: Encapsulation
/// This class encapsulates the database connection configuration and provides a method to establish database connections.
/// Other classes do not need to know the internal connection details.
/// </summary>
public class DatabaseConnection
{
    // Private field to store the database connection string.
    // Encapsulation: The connection details are hidden from other classes.        
    private readonly string connectionString =
        "Server=localhost;" +
        "Port=3306;" +
        "Database=university_library;" +
        "User ID=root;" +
        "Password=;";

    /// <summary>
    /// Creates and returns a new MySQL database connection.
    /// Return Type: MySqlConnection
    /// This method allows other classes, such as LibraryService,to establish database connections without directly handling the connection string.
    /// OOP Concept: Abstraction
    /// The database connection process is hidden behind this method.
    /// </summary>
    /// <returns>A new MySqlConnection object.</returns>
    public MySqlConnection GetConnection()
    {
        // Create a new MySQL connection using the configured connection string and return it to the calling class.
        return new MySqlConnection(connectionString);
    }
}