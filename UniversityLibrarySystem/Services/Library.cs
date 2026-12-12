using MySqlConnector;
using UniversityLibrarySystem.Database;
using UniversityLibrarySystem.Exceptions;
using UniversityLibrarySystem.Interfaces;
using UniversityLibrarySystem.Models;

namespace UniversityLibrarySystem.Services;

/// <summary>
/// Manages the main operations of the University Library Management System.
/// This class follows OOP principles such as encapsulation,abstraction, polymorphism, and dependency injection.
/// </summary>
public class Library
{
    // Encapsulation:
    // The database connection object is private, so external classes cannot directly access the internal database operations.
    private readonly DatabaseConnection _database = new();

    // Abstraction:
    // The interface allows the Library class to use different notification implementations without depending on a specific notification class.
    private INotifiable Inotifier;


    /// <summary>
    /// Initializes the Library service with a notification implementation.
    /// Dependency Injection: The notification object is supplied through the constructor
    /// instead of being created directly inside this class.
    /// </summary>
    /// <param name="notifier">Notification service implementing INotifiable.</param>
    public Library(INotifiable notifier)
    {
        Inotifier = notifier;
    }

    /// <summary>
    /// Changes the notification implementation at runtime.
    /// This provides flexibility to replace one notification service with another without modifying the Library class.
    /// </summary>
    /// <param name="notifier">New notification implementation.</param>
    public void SetNotifier(INotifiable notifier)
    {
        Inotifier = notifier;
    }

    /// <summary>
    /// Adds a new library item to the database.
    /// Polymorphism: The method accepts LibraryItem as the base class.
    /// Runtime type checking identifies whether the supplied object is a Book or Journal.
    /// This allows different item types to be handled through one common method.
    /// </summary>
    /// <param name="item">Library item to be added.</param>
    public void AddItem(LibraryItem item)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        string query = @"INSERT INTO LibraryItems
            (Title, AuthorOrPublisher, ItemType, ISBN, Volume, IsAvailable)
            VALUES
            (@Title, @Author, @Type, @ISBN, @Volume, @Available)";

        using var command = new MySqlCommand(query, connection);

        // Parameterized SQL queries protect against SQL injection and safely pass values to the database.
        command.Parameters.AddWithValue("@Title", item.Title);
        command.Parameters.AddWithValue("@Author", item.AuthorOrPublisher);
        command.Parameters.AddWithValue("@Available", item.IsAvailable);

        // Polymorphism:The actual object type determines which additional properties should be stored in the database.
        if (item is Book book)
        {
            command.Parameters.AddWithValue("@Type", "Book");
            command.Parameters.AddWithValue("@ISBN", book.ISBN);
            command.Parameters.AddWithValue("@Volume", DBNull.Value);
        }
        else if (item is Journal journal)
        {
            command.Parameters.AddWithValue("@Type", "Journal");
            command.Parameters.AddWithValue("@ISBN", DBNull.Value);
            command.Parameters.AddWithValue("@Volume", journal.Volume);
        }
        else
        {
            // Custom exception prevents unsupported item types from being inserted into the database.
            throw new LibraryException("Unsupported library item type.");
        }

        command.ExecuteNonQuery();

        Console.WriteLine("Library item added successfully.");
    }

    /// <summary>
    /// Registers a new library member.
    /// Encapsulation:Database operations are handled internally.
    /// Other classes only need to call AddMember().
    /// </summary>
    /// <param name="member">Member object containing registration details.</param>
    public void AddMember(Member member)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        string query = @"INSERT INTO Members
            (FullName, Email, PhoneNumber)
            VALUES (@Name, @Email, @Phone)";

        using var command = new MySqlCommand(query, connection);

        // Pass member information using SQL parameters.
        command.Parameters.AddWithValue("@Name", member.FullName);
        command.Parameters.AddWithValue("@Email", member.Email);
        command.Parameters.AddWithValue("@Phone", member.PhoneNumber);

        command.ExecuteNonQuery();

        Console.WriteLine("Member added successfully.");
    }

    // ==========================================
    // Display All Items
    // ==========================================
    public void DisplayAllItems()
    {
        using var connection = _database.GetConnection();
        connection.Open();

        string query = "SELECT * FROM LibraryItems";

        using var command = new MySqlCommand(query, connection);
        using var reader = command.ExecuteReader();

        Console.WriteLine("\n========== DISPLAY ALL LIBRARY ITEMS ==========");

        if (!reader.HasRows)
        {
            Console.WriteLine("No library items found.");
            return;
        }

        while (reader.Read())
        {
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"ID: {reader["ItemId"]}");
            Console.WriteLine($"Title: {reader["Title"]}");
            Console.WriteLine($"Author/Publisher: {reader["AuthorOrPublisher"]}");
            Console.WriteLine($"Type: {reader["ItemType"]}");

            if (reader["ISBN"] != DBNull.Value)
                Console.WriteLine($"ISBN: {reader["ISBN"]}");

            if (reader["Volume"] != DBNull.Value)
                Console.WriteLine($"Volume: {reader["Volume"]}");

            Console.WriteLine($"Available: {reader["IsAvailable"]}");
        }
    }

    // ==========================================
    // DISPLAY AVAILABLE ITEMS
    // ==========================================
    public void DisplayAvailableItems()
    {
        using var connection = _database.GetConnection();
        connection.Open();

        string query = @"SELECT * FROM LibraryItems
                         WHERE IsAvailable = TRUE";

        using var command = new MySqlCommand(query, connection);
        using var reader = command.ExecuteReader();

        Console.WriteLine("\n========== AVAILABLE LIBRARY ITEMS ==========");

        if (!reader.HasRows)
        {
            Console.WriteLine("No available items.");
            return;
        }

        while (reader.Read())
        {
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"ID: {reader["ItemId"]}");
            Console.WriteLine($"Title: {reader["Title"]}");
            Console.WriteLine($"Author: {reader["AuthorOrPublisher"]}");
            Console.WriteLine($"Type: {reader["ItemType"]}");
        }
    }

    // ==========================================
    // DISPLAY Members
    // ==========================================
    public void DisplayMembers()
    {
        using var connection = _database.GetConnection();
        connection.Open();

        string query = @"
            SELECT m.MemberId, m.FullName, m.Email, m.PhoneNumber,
                   COUNT(l.LoanId) AS BorrowedCount
            FROM Members m
            LEFT JOIN Loans l
                ON m.MemberId = l.MemberId
                AND l.ReturnDate IS NULL
            GROUP BY m.MemberId, m.FullName, m.Email, m.PhoneNumber";

        using var command = new MySqlCommand(query, connection);
        using var reader = command.ExecuteReader();

        Console.WriteLine("\n========== LIBRARY MEMBERS ==========");

        if (!reader.HasRows)
        {
            Console.WriteLine("No members found.");
            return;
        }

        while (reader.Read())
        {
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"Member ID: {reader["MemberId"]}");
            Console.WriteLine($"Name: {reader["FullName"]}");
            Console.WriteLine($"Email: {reader["Email"]}");
            Console.WriteLine($"Phone: {reader["PhoneNumber"]}");
            Console.WriteLine($"Currently Borrowed: {reader["BorrowedCount"]}");
        }
    }

    /// <summary>
    /// Allows a registered member to borrow a library item.
    /// A DB transaction ensures that the loan record and item availability are updated together.
    /// If an operation fails, the transaction is rolled back to prevent inconsistent database records.
    /// </summary>
    /// <param name="memberId">Unique ID of the borrowing member.</param>
    /// <param name="itemId">Unique ID of the selected library item.</param>
    public void BorrowItem(int memberId, int itemId)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            // check that the member exists.
            string memberQuery =
                "SELECT COUNT(*) FROM Members WHERE MemberId = @MemberId";

            using (var command = new MySqlCommand(memberQuery, connection, transaction))
            {
                command.Parameters.AddWithValue("@MemberId", memberId);

                if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                    throw new LibraryException("Member not found.");
            }

            // Check the number of currently borrowed
            string countQuery = @"
                SELECT COUNT(*) FROM Loans
                WHERE MemberId = @MemberId AND ReturnDate IS NULL";

            using (var command = new MySqlCommand(countQuery, connection, transaction))
            {
                command.Parameters.AddWithValue("@MemberId", memberId);

                int borrowedCount = Convert.ToInt32(command.ExecuteScalar());

                if (borrowedCount >= 3)
                    throw new LibraryException(
                        "A member cannot borrow more than 3 items.");
            }

            // Check item availability.
            string itemQuery = @"
                SELECT Title, IsAvailable
                FROM LibraryItems
                WHERE ItemId = @ItemId
                FOR UPDATE";

            string itemTitle;

            using (var command = new MySqlCommand(itemQuery, connection, transaction))
            {
                command.Parameters.AddWithValue("@ItemId", itemId);

                using var reader = command.ExecuteReader();

                if (!reader.Read())
                    throw new LibraryException("Library item not found.");

                itemTitle = reader.GetString("Title");

                bool isAvailable = reader.GetBoolean("IsAvailable");

                if (!isAvailable)
                    throw new LibraryException(
                        "This item is already borrowed and unavailable.");
            }

            // Calculate borrowing and due dates.
            DateTime borrowDate = DateTime.Now;
            DateTime dueDate = borrowDate.AddDays(22);

            // Insert the borrowing record into the Loans table.
            string insertQuery = @"
                INSERT INTO Loans
                (MemberId, ItemId, BorrowDate, DueDate, ReturnDate)
                VALUES
                (@MemberId, @ItemId, @BorrowDate, @DueDate, NULL)";

            using (var command = new MySqlCommand(insertQuery, connection, transaction))
            {
                command.Parameters.AddWithValue("@MemberId", memberId);
                command.Parameters.AddWithValue("@ItemId", itemId);
                command.Parameters.AddWithValue("@BorrowDate", borrowDate);
                command.Parameters.AddWithValue("@DueDate", dueDate);

                command.ExecuteNonQuery();

                int loanId = (int)command.LastInsertedId;

                // Update the item availability.
                string updateQuery = @"
                    UPDATE LibraryItems
                    SET IsAvailable = FALSE
                    WHERE ItemId = @ItemId";

                using var updateCommand =
                    new MySqlCommand(updateQuery, connection, transaction);

                updateCommand.Parameters.AddWithValue("@ItemId", itemId);
                updateCommand.ExecuteNonQuery();

                // Commit all database changes.
                // Both the loan record and availability update are permanently saved together.
                transaction.Commit();

                Console.WriteLine("\nBorrowing successful!");
                Console.WriteLine($"Loan ID: {loanId}");
                Console.WriteLine($"Item: {itemTitle}");
                Console.WriteLine($"Due Date: {dueDate:d}");

                // The Library class calls the interface method without needing to know how notifications are sent.
                Inotifier.SendNotification(
                    $"You borrowed '{itemTitle}'. Due date: {dueDate:d}");
            }
        }
        catch
        {
            // Rollback reverses uncommitted database changes if any borrowing operation fails.
            transaction.Rollback();
            // Re-throws the original exception for the calling application to handle.
            throw;
        }
    }

    // ==========================================
    // Display All Return Items
    // ==========================================
    /// <summary>
    /// Returns a previously borrowed library item.
    /// </summary>
    /// <param name="loanId">Unique ID of the loan record.</param>
    public void ReturnItem(int loanId)
    {
        // Establish a database connection.
        using var connection = _database.GetConnection();
        connection.Open();

        // Begin a transaction to maintain database consistency.
        // If an operation fails, all changes can be rolled back.
        using var transaction = connection.BeginTransaction();

        try
        {
            // Retrieve the borrowed item's ID and return date.
            // FOR UPDATE locks the selected record during the transaction to prevent conflicting updates.
            string selectQuery = @"
                SELECT ItemId, ReturnDate
                FROM Loans
                WHERE LoanId = @LoanId
                FOR UPDATE";

            int itemId;

            using (var command = new MySqlCommand(selectQuery, connection, transaction))
            {
                // Use a parameterized query for safer database access.
                command.Parameters.AddWithValue("@LoanId", loanId);

                using var reader = command.ExecuteReader();

                // Validate whether the loan record exists.
                if (!reader.Read())
                    throw new LibraryException("Loan not found.");

                itemId = reader.GetInt32("ItemId");

                // Prevent returning the same item more than once.
                if (reader["ReturnDate"] != DBNull.Value)
                    throw new LibraryException("This item has already been returned.");
            }

            // Update the loan record with the current return date.
            string returnQuery = @"
                UPDATE Loans
                SET ReturnDate = @ReturnDate
                WHERE LoanId = @LoanId";

            using (var command = new MySqlCommand(returnQuery, connection, transaction))
            {
                command.Parameters.AddWithValue("@ReturnDate", DateTime.Now);
                command.Parameters.AddWithValue("@LoanId", loanId);

                command.ExecuteNonQuery();
            }

            // Make the returned library item available for borrowing.
            string updateQuery = @"
                UPDATE LibraryItems
                SET IsAvailable = TRUE
                WHERE ItemId = @ItemId";

            using (var command = new MySqlCommand(updateQuery, connection, transaction))
            {
                command.Parameters.AddWithValue("@ItemId", itemId);
                command.ExecuteNonQuery();
            }

            // Retrieve the item title to display a confirmation message.
            string titleQuery =
                "SELECT Title FROM LibraryItems WHERE ItemId = @ItemId";

            string itemTitle;

            using (var command = new MySqlCommand(titleQuery, connection, transaction))
            {
                command.Parameters.AddWithValue("@ItemId", itemId);
                itemTitle = Convert.ToString(command.ExecuteScalar()) ?? "Library item";
            }

            // Commit permanently saves all database changes.
            transaction.Commit();

            Console.WriteLine($"\nReturn successful: {itemTitle}");

            // Notify the member after successful database operations.
            Inotifier.SendNotification(
                $"You returned '{itemTitle}'. Thank you.");
        }
        catch
        {
            // Roll back all database changes if an operation fails.
            transaction.Rollback();
            // Re-throw the exception so the calling layer can handle and display the error appropriately.
            throw;
        }
    }

    // ==========================================
    // Display All Loans
    // ==========================================
    /// <summary>
    /// Retrieves and displays all loan records from the database.
    /// </summary>
    public void DisplayAllLoans()
    {
        // Establish a database connection using the DatabaseConnection class.
        using var connection = _database.GetConnection();
        // Open the database connection before executing SQL.
        connection.Open();

        // SQL JOIN retrieves related information from Loans, Members, and LibraryItems tables.
        // This avoids displaying only foreign key IDs.
        string query = @"
            SELECT l.LoanId, m.FullName, i.Title,
                   l.BorrowDate, l.DueDate, l.ReturnDate
            FROM Loans l
            INNER JOIN Members m ON l.MemberId = m.MemberId
            INNER JOIN LibraryItems i ON l.ItemId = i.ItemId
            ORDER BY l.LoanId";

        // Create a command object to execute the SQL query.
        using var command = new MySqlCommand(query, connection);
        // ExecuteReader retrieves multiple records from the database.
        using var reader = command.ExecuteReader();

        Console.WriteLine("\n========== ALL LOANS ==========");

        // Check whether the query returned any records.
        // displaying a meaningful message when the loan table is empty.
        if (!reader.HasRows)
        {
            Console.WriteLine("No loans recorded.");
            return;
        }

        // Read database records one by one.
        while (reader.Read())
        {
            // ReturnDate is NULL when an item has not yet been returned.
            // DBNull.Value represents SQL NULL in C#.
            string status = reader["ReturnDate"] == DBNull.Value
                ? "Borrowed"
                : "Returned";

            // Display the retrieved loan information.
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"Loan ID: {reader["LoanId"]}");
            Console.WriteLine($"Member: {reader["FullName"]}");
            Console.WriteLine($"Item: {reader["Title"]}");
            Console.WriteLine($"Borrow Date: {reader["BorrowDate"]}");
            Console.WriteLine($"Due Date: {reader["DueDate"]}");
            Console.WriteLine($"Status: {status}");
        }
    }

    // ==========================================
    // Display Member Loans
    // ==========================================
    /// <summary>
    /// Displays all loan records belonging to a specific member.
    /// </summary>
    /// <param name="memberId">
    /// Unique identifier of the library member.
    /// </param>
    public void DisplayMemberLoans(int memberId)
    {
        // Establish and open the database connection.        
        using var connection = _database.GetConnection();
        connection.Open();

        // Retrieve loans associated with the specified member.
        // INNER JOIN retrieves the corresponding library item title.
        string query = @"
            SELECT l.LoanId, i.Title, l.BorrowDate,
                   l.DueDate, l.ReturnDate
            FROM Loans l
            INNER JOIN LibraryItems i ON l.ItemId = i.ItemId
            WHERE l.MemberId = @MemberId
            ORDER BY l.LoanId";

        // Create a command using the SQL query and connection.
        using var command = new MySqlCommand(query, connection);
        // Parameterized query helps prevent SQL injection.
        command.Parameters.AddWithValue("@MemberId", memberId);

        // Execute the query and retrieve matching records.
        using var reader = command.ExecuteReader();

        Console.WriteLine("\n========== MEMBER LOANS ==========");

        // Handle the situation where the member has no loan history.
        if (!reader.HasRows)
        {
            Console.WriteLine("No loans found for this member.");
            return;
        }

        // Iterate through all loan records returned by the query.
        while (reader.Read())
        {
            // Determine whether the item has been returned.
            string status = reader["ReturnDate"] == DBNull.Value
                ? "Borrowed"
                : "Returned";

            // Display individual member loan details.
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"Loan ID: {reader["LoanId"]}");
            Console.WriteLine($"Item: {reader["Title"]}");
            Console.WriteLine($"Borrow Date: {reader["BorrowDate"]}");
            Console.WriteLine($"Due Date: {reader["DueDate"]}");
            Console.WriteLine($"Status: {status}");
        }
    }

    // ==========================================
    // Display Overdue Loans
    // ==========================================
    /// <summary>
    /// Retrieves and displays all overdue library loans.
    /// </summary>
    public void DisplayOverdueLoans()
    {
        // Get a database connection and open it.
        using var connection = _database.GetConnection();
        connection.Open();

        // Retrieve loans that have not been returned and whose due dates have already passed.
        // NOW() obtains the current date and time from the MySQL database server.
        string query = @"
            SELECT l.LoanId, m.FullName, i.Title, l.DueDate
            FROM Loans l
            INNER JOIN Members m ON l.MemberId = m.MemberId
            INNER JOIN LibraryItems i ON l.ItemId = i.ItemId
            WHERE l.ReturnDate IS NULL
            AND l.DueDate < NOW()
            ORDER BY l.DueDate";

        // Prepare the SQL command.
        using var command = new MySqlCommand(query, connection);
        // Execute the query and retrieve overdue loan records.
        using var reader = command.ExecuteReader();

        Console.WriteLine("\n========== OVERDUE LOANS ==========");

        // Display a message if no overdue loans exist.
        if (!reader.HasRows)
        {
            Console.WriteLine("No overdue loans.");
            return;
        }

        // Iterate through the overdue loan records.
        while (reader.Read())
        {
            // Display relevant overdue loan information.
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"Loan ID: {reader["LoanId"]}");
            Console.WriteLine($"Member: {reader["FullName"]}");
            Console.WriteLine($"Item: {reader["Title"]}");
            Console.WriteLine($"Due Date: {reader["DueDate"]}");
        }
    }
}
