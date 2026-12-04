namespace UniversityLibrarySystem.Exceptions;

/// <summary>
/// Represents a custom exception class for handling library-specific errors and business rule violations.
/// OOP Concept: Inheritance
/// This class inherits from the built-in Exception class,
/// allowing the application to define and handle custom errors.
/// </summary>
public class LibraryException : Exception
{
    /// <summary>
    /// Initializes a new instance of the LibraryException class
    /// with a descriptive error message.
    /// The base(message) constructor passes the error message to the parent Exception class.
    /// </summary>
    /// <param name="message">
    /// A description of the library-related error.
    /// </param>
    //A member tries to borrow more than 3 items
    //An unavailable item is borrowed
    // An item is returned twice 
    //Invalid library member or item IDs.
    public LibraryException(string message) : base(message)
    {
        // The parent Exception class manages the error message.        
    }
}
