using UniversityLibrarySystem.Interfaces;
namespace UniversityLibrarySystem.Services;

public class EmailNotifier : INotifiable
{
    public void SendNotification(string message)
    {
        Console.WriteLine("\n---------- EMAIL NOTIFICATION ----------");
        Console.WriteLine("Èmail: This is Library Member Email Notification - Your book has been borrowed successfully.");
        Console.WriteLine($"Message: {message}");
        Console.WriteLine("----------------------------------------");
    }
}
