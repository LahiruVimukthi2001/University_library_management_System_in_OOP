namespace UniversityLibrarySystem.Models;

/// <summary>
/// Represents a journal in the University Library Management System.
/// OOP Concepts:
/// Inheritance - Journal inherits common properties and methods from the LibraryItem base class.
/// Polymorphism - Overrides the GetDetails() method to provide journal-specific information.
/// Encapsulation - Uses properties to manage journal data.
/// </summary>
public class Journal : LibraryItem
{

    /// <summary>
    /// Gets and set the volume number of the journal
    /// This property stores the journal's publication volume.
    /// </summary>
    public int Volume { get; set; }

    /// <summary>
    /// Initializes a new Journal object
    /// The base constructor initializes the common library item properties such as ID, Title, and Publisher.
    /// </summary>
    /// <param name="id">Unique identification number of the journal</param>
    /// <param name="title">Title of the journal</param>
    /// <param name="publisher">Name of the publishing organization</param>
    /// <param name="volume">Publication volume number</param>
    public Journal(int id, string title, string publisher, int volume) : base(id, title, publisher)
    {
        // Initialize the journal-specific volume property
        Volume = volume;
    }

    /// <summary>
    /// Overrides the base class GetDetails() method.
    /// Polymorphism: This method provides a specialized implementation for Journal objects while 
    /// maintaining the common method signature defined in the LibraryItem base class.
    /// </summary>
    /// <returns>A formatted string containing journal information</returns>
    public override string GetDetails()
    {
        return $"[JOURNAL] ID: {Id} | Title: {Title} | Publisher: {AuthorOrPublisher} | Volume: {Volume} | Available: {IsAvailable}";
    }
}
