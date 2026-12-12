using UniversityLibrarySystem.Interfaces;
namespace UniversityLibrarySystem.Services;

/// <summary>
/// Handles email-style notifications within the University Library System.
/// OOP Concepts:
/// Interface Implementation: This class implements the INotifiable interface.
/// Abstraction: The interface defines what notification functionality is required,while this class provides the actual implementation.
/// Polymorphism: EmailNotifier can be used through an INotifiable reference,allowing different notification implementations to be substituted.
/// </summary>
public class EmailNotifier : INotifiable
{
    /// <summary>
        /// Sends a notification message to the library member.
        /// In this application, the notification is simulated using Console.WriteLine(). 
        /// It does not send a real email
        /// Parameter: message - Contains the notification details to be displayed.
        /// </summary>
        /// <param name="message">The notification message</param>
    public void SendNotification(string message)
    {
        // Display the email notification 
        Console.WriteLine("\n---------- EMAIL NOTIFICATION ----------");
        Console.WriteLine("Èmail: This is Library Member Email Notification - Your book has been borrowed successfully.");
        Console.WriteLine($"Message: {message}");
        Console.WriteLine("----------------------------------------");
    }
}
