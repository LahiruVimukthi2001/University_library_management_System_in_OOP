using UniversityLibrarySystem.Interfaces;
namespace UniversityLibrarySystem.Services;

public class SmsNotifier : INotifiable
{
    public void SendNotification(string message)
    {
        Console.WriteLine("\n------------ SMS NOTIFICATION ----------");
        Console.WriteLine("Mobile: This is Library Member SMS Notification - Your book has been returned successfully.");
        Console.WriteLine($"SMS: {message}");
        Console.WriteLine("----------------------------------------");
    }
}
