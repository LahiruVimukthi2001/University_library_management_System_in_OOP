namespace UniversityLibrarySystem.Interfaces;

/// <summary>
/// Defines a common contract for classes that need to send notifications.///
/// OOP Concept: Abstraction
/// An interface provides abstraction by specifying WHAT a class
/// must do without defining HOW the functionality is implemented.///
/// Any class implementing INotifiable must provide its own
/// implementation of the SendNotification() method.
/// </summary>
public interface INotifiable
{
    /// <summary>
    /// Sends a notification message to the intended recipient.
    /// The actual notification mechanism depends on the implementing class. 
    /// For example:
    /// - EmailNotifier can send notifications through email.
    /// - SMSNotifier could send notifications through SMS.    ///
    /// OOP Concept: Polymorphism
    /// Different classes can implement this method in different ways
    /// while following the same interface contract.
    /// </summary>
    /// <param name="message">
    /// The notification message that needs to be sent.
    /// </param>
    void SendNotification(string message);
}
