using UniversityLibrarySystem.Interfaces;
namespace UniversityLibrarySystem.Services;

/// <summary>
/// SmsNotifier class is responsible for sending SMS notifications to library members.
/// OOP Concepts:
/// Interface Implementation - Implements the INotifiable interface.
/// Abstraction - Uses the INotifiable interface to define notification behaviour without exposing implementation details.
/// Polymorphism - This class can be used wherever an INotifiable object is expected.
/// </summary>
public class SmsNotifier : INotifiable
{
    /// <summary>
    /// Send an SMS notification to inform the library member about a library-related activity.
    /// </summary>
    /// <param name="message">
    /// The notification message that needs to be sent.
    /// </param>
    public void SendNotification(string message)
    {
        // Display the sms notification 
        Console.WriteLine("\n------------ SMS NOTIFICATION ----------");
        Console.WriteLine("Mobile: This is Library Member SMS Notification - Your book has been returned successfully.");
        Console.WriteLine($"SMS: {message}");
        Console.WriteLine("----------------------------------------");
    }
}
