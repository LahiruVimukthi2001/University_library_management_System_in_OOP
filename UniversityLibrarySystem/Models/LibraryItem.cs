namespace UniversityLibrarySystem.Models;

/// <summary>
/// Abstract base class representing a general item in the university library.
/// OOP Concept: Abstraction
/// This class provides common properties and behaviours for all library items.
/// It cannot be instantiated directly. Instead, derived classes such as Book and Journal inherit its common functionality.
/// OOP Concept: Encapsulation
/// Private fields protect the internal data, while public properties provide controlled access to the object's information.
/// </summary>
public abstract class LibraryItem
{
    // Private fields: Encapsulation is used to protect the object's data
    private int id;
    private string title;
    private string authorOrPublisher;
    private bool isAvailable;

    /// <summary>
    /// Gets the unique identification number of the library item.
    /// The private setter prevents external classes from changing the ID after the object has been created.
    /// </summary>
    public int Id
    {
        get => id;
        private set => id = value;
    }

    /// <summary>
    /// Gets or sets the title of the library item.
    /// Data validation ensures that the title cannot be null,empty, or contain only whitespace.
    /// </summary>
    public string Title
    {
        get => title;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Title cannot be empty.");
            title = value;
        }
    }

    /// <summary>
    /// Gets or sets the author or publisher of the library item
    /// Validation prevents invalid author or publisher information
    /// </summary>
    public string AuthorOrPublisher
    {
        get => authorOrPublisher;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Author or publisher cannot be empty.");
            authorOrPublisher = value;
        }
    }

    /// <summary>
    /// Gets or sets the availability status of the library item
    /// True  = Item is available.
    /// False = Item is currently borrowed or unavailable.
    /// </summary>
    public bool IsAvailable
    {
        get => isAvailable;
        set => isAvailable = value;
    }

    #pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    /// <summary>
    /// Protected constructor used by derived classes
    /// OOP CONCEPT: Inheritance
    /// The Book and Journal classes can call this constructor using the base keyword to initialize common properties.
    /// Constructor validation ensures that every library item has a valid ID, title, and author/publisher.
    /// </summary>
    /// <param name="id">Unique library item ID</param>
    /// <param name="title">Title of the item</param>
    /// <param name="authorOrPublisher">Author or publisher name</param>
    protected LibraryItem(int id, string title, string authorOrPublisher)
    #pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    {
        if (id <= 0)
            throw new ArgumentException("Item ID must be greater than zero.");

        Id = id;
        Title = title;
        AuthorOrPublisher = authorOrPublisher;

        // New library items are available by default
        IsAvailable = true;
    }

    /// <summary>
    /// Abstract method that must be implemented by derived classes
    /// OOP CONCEPT: Abstraction and Polymorphism 
    /// Each derived class provides its own implementation of GetDetails(), allowing different library item types to display their information differently.
    /// </summary>
    /// <returns>Formatted details of the library item</returns>
    public abstract string GetDetails();
}
