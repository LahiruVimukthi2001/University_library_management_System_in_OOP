namespace UniversityLibrarySystem.Models;

/// <summary>
/// Represents a loan transaction between a library member and a library item
/// OOP Concepts:
/// Encapsulation - Properties control access to loan information
/// Constructor - Initializes a loan object with required details
/// Object Composition - Connects a Member and LibraryItem objects to a single Loan object.
/// </summary>
public class Loan
{
    // Unique identifier assigned to each loan transaction
    // Read-only properties prevent external modification after initialization
    public int LoanId { get; }

    // Stores the member who borrowed the library item
    public Member Member { get; }

    // Stores the book or other library item being borrowed
    public LibraryItem Item { get; }

    // Records the date on which the item was borrowed
    public DateTime BorrowDate { get; }

    // Specifies the expected return date of the borrowed item
    public DateTime DueDate { get; }

    // Null property because an item may not have been returned yet
    // Private set ensures that only this class can update the return date
    public DateTime? ReturnDate { get; private set; }

    /// <summary>
    /// Constructor initializes a new Loan object
    /// It receives the member, library item, and relevant loan dates
    /// </summary>
    public Loan(int loanId, Member member, LibraryItem item, DateTime borrowDate, DateTime dueDate)
    {
        LoanId = loanId;
        Member = member;
        Item = item;
        BorrowDate = borrowDate;
        DueDate = dueDate;
    }

    /// <summary>
    /// Marks the borrowed library item as returned
    /// Encapsulation: The ReturnDate property has a private setter, so external classes cannot directly change the return date.    
    /// Exception Handling: Prevents the same loan from being returned more than once.
    /// </summary>
    public void MarkAsReturned()
    {
        // Check whether the item has already been returned
        if (ReturnDate.HasValue) 
            throw new InvalidOperationException("This loan has already been returned.");
            
            // Update the return date after successful validation
            ReturnDate = DateTime.Now;
    }
}
