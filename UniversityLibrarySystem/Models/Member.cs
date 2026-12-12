namespace UniversityLibrarySystem.Models;

/// <summary>
    /// Represents a library member who can borrow and return library items.
    /// OOP Concepts:
    /// Encapsulation - Borrowed items are stored in a private collection
    /// Constructor Overloading - Supports creating members with different details
    /// Abstraction - Provides methods to manage borrowed items without exposing the internal collection directly
    /// </summary>
public class Member
{
    // Read-only property: MemberId is assigned during object construction and cannot be changed afterwards.
    public int MemberId { get; }

    // Public properties allow access to member information
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }

    // The private collection prevents external classes from directly modifying the member's borrowed items.
    private readonly List <LibraryItem> borrowedItems = new();

    // Provides read-only access to the borrowed items.
    // External classes can view the collection but cannot modify it.
    public IReadOnlyList<LibraryItem> BorrowedItems => borrowedItems.AsReadOnly();

    /// <summary>
    /// Constructor overloading - Short constructor
    /// Creates a member using only the member ID and full name
    /// The remaining details are assigned default values
    /// </summary>
    public Member(int memberId, string fullName) : this(memberId, fullName, "Not provided", "Not provided")
    {
    }

    /// <summary>
    /// Full constructor
    /// Initializes a member with all personal information.
    /// </summary>
    /// <param name="memberId">Unique identifier of the member</param>
    /// <param name="fullName">Full name of the member</param>
    /// <param name="email">Email address of the member</param>
    /// <param name="phoneNumber">Contact number of the member</param>
    public Member(int memberId, string fullName, string email, string phoneNumber)
    {
        // Validation ensures that invalid member IDs are not accepted
        if (memberId <= 0)
            throw new ArgumentException("Member ID must be greater than zero.");
            
        // Initialize object properties using constructor parameters
        MemberId = memberId;
        FullName = fullName;
        Email = email;
        PhoneNumber = phoneNumber;
    }

    /// <summary>
    /// Add a library item to the member's borrowed item collection
    /// </summary>
    /// <param name="item">The library item being borrowed</param>
    public void AddBorrowedItem(LibraryItem item)
    {
        // Add the borrowed item to the private collection
        borrowedItems.Add(item);
    }

    /// <summary>
    /// Removes a library item from the member's borrowed collection
    /// when the item is returned
    /// </summary>
    /// <param name="item">The library item being returned</param>
    public void RemoveBorrowedItem(LibraryItem item)
    {
        // Remove the returned item from the collection
        borrowedItems.Remove(item);
    }
}
