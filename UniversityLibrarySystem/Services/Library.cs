using MySqlConnector;
using UniversityLibrarySystem.Database;
using UniversityLibrarySystem.Exceptions;
using UniversityLibrarySystem.Interfaces;
using UniversityLibrarySystem.Models;

namespace UniversityLibrarySystem.Services;

public class Library
{
    private readonly DatabaseConnection _database = new();
    private INotifiable Inotifier;

    public Library(INotifiable notifier)
    {
        Inotifier = notifier;
    }

    // Change notification method
    public void SetNotifier(INotifiable notifier)
    {
        Inotifier = notifier;
    }

    // ==========================================
    // ADD LIBRARY ITEM
    // ==========================================

    public void AddItem(LibraryItem item)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        string query = @"INSERT INTO LibraryItems
            (Title, AuthorOrPublisher, ItemType, ISBN, Volume, IsAvailable)
            VALUES
            (@Title, @Author, @Type, @ISBN, @Volume, @Available)";

        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@Title", item.Title);
        command.Parameters.AddWithValue("@Author", item.AuthorOrPublisher);
        command.Parameters.AddWithValue("@Available", item.IsAvailable);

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
            throw new LibraryException("Unsupported library item type.");
        }

        command.ExecuteNonQuery();

        Console.WriteLine("Library item added successfully.");
    }

    // ==========================================
    // ADD MEMBER
    // ==========================================

    public void AddMember(Member member)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        string query = @"INSERT INTO Members
            (FullName, Email, PhoneNumber)
            VALUES (@Name, @Email, @Phone)";

        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@Name", member.FullName);
        command.Parameters.AddWithValue("@Email", member.Email);
        command.Parameters.AddWithValue("@Phone", member.PhoneNumber);

        command.ExecuteNonQuery();

        Console.WriteLine("Member added successfully.");
    }

    // ==========================================
    // DISPLAY ALL ITEMS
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
    // DISPLAY MEMBERS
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

    // ==========================================
    // BORROW ITEM
    // ==========================================

    public void BorrowItem(int memberId, int itemId)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            // Check member
            string memberQuery =
                "SELECT COUNT(*) FROM Members WHERE MemberId = @MemberId";

            using (var command = new MySqlCommand(memberQuery, connection, transaction))
            {
                command.Parameters.AddWithValue("@MemberId", memberId);

                if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                    throw new LibraryException("Member not found.");
            }

            // Check maximum borrowed items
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

            // Check item availability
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

            DateTime borrowDate = DateTime.Now;
            DateTime dueDate = borrowDate.AddDays(22);

            // Insert loan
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

                // Update availability
                string updateQuery = @"
                    UPDATE LibraryItems
                    SET IsAvailable = FALSE
                    WHERE ItemId = @ItemId";

                using var updateCommand =
                    new MySqlCommand(updateQuery, connection, transaction);

                updateCommand.Parameters.AddWithValue("@ItemId", itemId);
                updateCommand.ExecuteNonQuery();

                transaction.Commit();

                Console.WriteLine("\nBorrowing successful!");
                Console.WriteLine($"Loan ID: {loanId}");
                Console.WriteLine($"Item: {itemTitle}");
                Console.WriteLine($"Due Date: {dueDate:d}");

                Inotifier.SendNotification(
                    $"You borrowed '{itemTitle}'. Due date: {dueDate:d}");
            }
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    // ==========================================
    // RETURN ITEM
    // ==========================================

    public void ReturnItem(int loanId)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            string selectQuery = @"
                SELECT ItemId, ReturnDate
                FROM Loans
                WHERE LoanId = @LoanId
                FOR UPDATE";

            int itemId;

            using (var command = new MySqlCommand(selectQuery, connection, transaction))
            {
                command.Parameters.AddWithValue("@LoanId", loanId);

                using var reader = command.ExecuteReader();

                if (!reader.Read())
                    throw new LibraryException("Loan not found.");

                itemId = reader.GetInt32("ItemId");

                if (reader["ReturnDate"] != DBNull.Value)
                    throw new LibraryException("This item has already been returned.");
            }

            // Update loan return date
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

            // Update item availability
            string updateQuery = @"
                UPDATE LibraryItems
                SET IsAvailable = TRUE
                WHERE ItemId = @ItemId";

            using (var command = new MySqlCommand(updateQuery, connection, transaction))
            {
                command.Parameters.AddWithValue("@ItemId", itemId);
                command.ExecuteNonQuery();
            }

            // Get item title
            string titleQuery =
                "SELECT Title FROM LibraryItems WHERE ItemId = @ItemId";

            string itemTitle;

            using (var command = new MySqlCommand(titleQuery, connection, transaction))
            {
                command.Parameters.AddWithValue("@ItemId", itemId);
                itemTitle = Convert.ToString(command.ExecuteScalar()) ?? "Library item";
            }

            transaction.Commit();

            Console.WriteLine($"\nReturn successful: {itemTitle}");

            Inotifier.SendNotification(
                $"You returned '{itemTitle}'. Thank you.");
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    // ==========================================
    // DISPLAY ALL LOANS
    // ==========================================

    public void DisplayAllLoans()
    {
        using var connection = _database.GetConnection();
        connection.Open();

        string query = @"
            SELECT l.LoanId, m.FullName, i.Title,
                   l.BorrowDate, l.DueDate, l.ReturnDate
            FROM Loans l
            INNER JOIN Members m ON l.MemberId = m.MemberId
            INNER JOIN LibraryItems i ON l.ItemId = i.ItemId
            ORDER BY l.LoanId";

        using var command = new MySqlCommand(query, connection);
        using var reader = command.ExecuteReader();

        Console.WriteLine("\n========== ALL LOANS ==========");

        if (!reader.HasRows)
        {
            Console.WriteLine("No loans recorded.");
            return;
        }

        while (reader.Read())
        {
            string status = reader["ReturnDate"] == DBNull.Value
                ? "Borrowed"
                : "Returned";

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
    // DISPLAY MEMBER LOANS
    // ==========================================

    public void DisplayMemberLoans(int memberId)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        string query = @"
            SELECT l.LoanId, i.Title, l.BorrowDate,
                   l.DueDate, l.ReturnDate
            FROM Loans l
            INNER JOIN LibraryItems i ON l.ItemId = i.ItemId
            WHERE l.MemberId = @MemberId
            ORDER BY l.LoanId";

        using var command = new MySqlCommand(query, connection);
        command.Parameters.AddWithValue("@MemberId", memberId);

        using var reader = command.ExecuteReader();

        Console.WriteLine("\n========== MEMBER LOANS ==========");

        if (!reader.HasRows)
        {
            Console.WriteLine("No loans found for this member.");
            return;
        }

        while (reader.Read())
        {
            string status = reader["ReturnDate"] == DBNull.Value
                ? "Borrowed"
                : "Returned";

            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"Loan ID: {reader["LoanId"]}");
            Console.WriteLine($"Item: {reader["Title"]}");
            Console.WriteLine($"Borrow Date: {reader["BorrowDate"]}");
            Console.WriteLine($"Due Date: {reader["DueDate"]}");
            Console.WriteLine($"Status: {status}");
        }
    }

    // ==========================================
    // DISPLAY OVERDUE LOANS
    // ==========================================

    public void DisplayOverdueLoans()
    {
        using var connection = _database.GetConnection();
        connection.Open();

        string query = @"
            SELECT l.LoanId, m.FullName, i.Title, l.DueDate
            FROM Loans l
            INNER JOIN Members m ON l.MemberId = m.MemberId
            INNER JOIN LibraryItems i ON l.ItemId = i.ItemId
            WHERE l.ReturnDate IS NULL
            AND l.DueDate < NOW()
            ORDER BY l.DueDate";

        using var command = new MySqlCommand(query, connection);
        using var reader = command.ExecuteReader();

        Console.WriteLine("\n========== OVERDUE LOANS ==========");

        if (!reader.HasRows)
        {
            Console.WriteLine("No overdue loans.");
            return;
        }

        while (reader.Read())
        {
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"Loan ID: {reader["LoanId"]}");
            Console.WriteLine($"Member: {reader["FullName"]}");
            Console.WriteLine($"Item: {reader["Title"]}");
            Console.WriteLine($"Due Date: {reader["DueDate"]}");
        }
    }
}
