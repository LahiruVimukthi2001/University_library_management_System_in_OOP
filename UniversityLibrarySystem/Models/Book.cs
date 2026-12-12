namespace UniversityLibrarySystem.Models;

/// <summary>
/// Represents a books in the University Library Management System.
/// Inherits common properties and behaviours from the LibraryItem base class.
/// </summary>
public class Book : LibraryItem
{
    // Encapsulation:The ISBN property stores the unique International Standard Book Number.
    // It is publicly accessible through a property with get and set accessors.
    /// <summary>
    /// Gets or sets the International Standard Book Number (ISBN) of the book.
    /// </summary>
    public string ISBN { get; set; }

    /// <summary>
    /// Initializes a new Book object with its basic information.
    /// </summary>
    /// <param name="id">Unique identification number of the book</param>
    /// <param name="title">Title of the book</param>
    /// <param name="author">Name of the book's author</param>
    /// <param name="isbn">International Standard Book Number</param>
    public Book(int id, string title, string author, string isbn) : base(id, title, author)
    {
        // Inheritance: The base keyword calls the constructor of the parent class (LibraryItem).
        // Common properties such as Id, Title and AuthorOrPublisher are initialized by the parent class constructor.
        ISBN = isbn;
    }

    /// <summary>
    /// Returns formatted information about the book
    /// </summary>
    /// <returns>A formatted string containing the book details</returns>
    public override string GetDetails()
    {
        // Method Overriding (Runtime Polymorphism):
        // The override keyword provides a specific implementation of
        // the GetDetails() method inherited from the LibraryItem class.
        // This allows Book objects to display book-specific information,including ISBN, while other library items can provide their own details.
        return $"[BOOK] ID: {Id} | Title: {Title} | Author: {AuthorOrPublisher} | ISBN: {ISBN} | Available: {IsAvailable}";
    }
}
