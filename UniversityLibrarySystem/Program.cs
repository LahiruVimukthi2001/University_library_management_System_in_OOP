using UniversityLibrarySystem.Exceptions;
using UniversityLibrarySystem.Interfaces;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Services;
namespace UniversityLibrarySystem;

/*
 * CLASS: Program
 * Purpose:
 * This is the main entry point of the University Library Management System.
 * It controls the console-based user interface and coordinates user interactions with the Library service class. 
 * OOP Concepts: 
 * Abstraction - The program communicates with the library through public methods rather than handling internal library operations.
 * Polymorphism - The INotifiable interface allows different notification implementations (EmailNotifier and SmsNotifier) to be used.
 */
internal class Program
{
    /*
     * Main Method
     * The Main() method is the entry point of a C# console application. Program execution starts from this method.
     */
    private static void Main()
    {
        /*
         * Interface AND Polymorphism
         * An object of EmailNotifier is created and assigned to an INotifiable interface reference.
         * This demonstrates polymorphism because the interface reference can represent different classes that implement INotifiable.
         * It also demonstrates loose coupling because the Library class depends on an abstraction (INotifiable), rather than a specific notification implementation.
         */
        INotifiable notifier = new EmailNotifier();

         /*
         * Object Creation
         * Creating an instance of the Library class.
         * The notifier object is passed through the constructor.
         * This is an example of constructor dependency injection.
         */
        var library = new Library(notifier);

        /*
        // add Sample library items books (id,title,author,isbn)
        library.AddItem(new Book(101, "C Programming", "John Smith", "ISBN-001"));
        library.AddItem(new Book(102, "C# Programming", "Robert Martin", "ISBN-002"));
        library.AddItem(new Book(103, "Java Programming", "Thomas Connolly", "ISBN-003"));
        // Sample library items Journal (id,title,publisher,volume)
        library.AddItem(new Journal(201, "Computer Science Journal", "Oxford Publisher", 5));
        library.AddItem(new Journal(202, "Data Science Journal", "Springer Publisher", 3));

        // add Sample members (memberId,fullName,mail,phoneNumber)
        library.AddMember(new Member(1, "Lahiru", "lahiru@gmail.com", "0771234567"));
        library.AddMember(new Member(2, "Kamal", "kamal@gmail.com", "0711234567"));
        library.AddMember(new Member(3, "Nimal", "nimal@gmail.com", "0715889367"));
        library.AddMember(new Member(4, "Amal", "amal@gmail.com", "0716423587"));
        library.AddMember(new Member(5, "Sadun", "sadun@gmail.com", "0749875413"));

        //Console.WriteLine("===========================================");
        */

        /*
         * Control Variable
         * The running variable controls the execution of the main menu.
         * A while loop repeatedly displays the menu until the user selects the exit option.
         * Boolean values:
         * true  - Continue running the application.
         * false - Stop the application.
         */
        bool running = true;
        // Repeatedly display the menu while the application is running
        while (running)
        {
            // Display all available menu options
            ShowMenu();
            // Read the user's menu selection
            Console.Write("Enter your choice: ");
            string? choice = Console.ReadLine();

            /*
             * Exception Handling
             * The try-catch structure prevents the application from terminating unexpectedly when an operation fails.
             * Different exception types are handled separately to provide meaningful error messages to the user.
             */
            try
            {
                /*
                 * Switch Statement
                 * The switch statement checks the user's selection and executes the corresponding library operation.
                 * This improves readability compared with multiple nested if-else statements.
                 */
                switch (choice)
                {
                    case "1":  library.DisplayAllItems();        break;
                    case "2":  library.DisplayAvailableItems();  break;
                    case "3":  library.DisplayMembers();         break;

                    case "4":
                        int memberId = ReadInt("Enter Member ID: ");
                        int itemId = ReadInt("Enter Item ID: ");
                        library.BorrowItem(memberId, itemId);    break;

                    case "5":
                        int loanId = ReadInt("Enter Loan ID: ");
                        library.ReturnItem(loanId);              break;

                    case "6":  library.DisplayAllLoans();        break;

                    case "7":
                        int selectedMemberId = ReadInt("Enter Member ID: ");
                        library.DisplayMemberLoans(selectedMemberId);      break;

                    case "8":  library.DisplayOverdueLoans();    break;

                    case "9":
                        Console.WriteLine("1. Email notification");
                        Console.WriteLine("2. SMS notification");
                        string? method = Console.ReadLine();

                        if (method == "1")
                        {
                            notifier = new EmailNotifier();
                            library.SetNotifier(notifier);
                            Console.WriteLine("Email notification selected.");
                        }
                        else if (method == "2")
                        {
                            notifier = new SmsNotifier();
                            library.SetNotifier(notifier);
                            Console.WriteLine("SMS notification selected.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid notification option.");
                        }
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Thank you for using the University Library System!");
                        break;

                    default:  Console.WriteLine("Invalid menu choice. Try again.");   break;
                }
            }
            catch (LibraryException ex)
            {
                Console.WriteLine($"LIBRARY ERROR: {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("INPUT ERROR: Please enter a valid number.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UNEXPECTED ERROR: {ex.Message}");
            }

            if (running)
            {
                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }
    }

    /*
     * Method: ShowMenu()
     * Purpose: Displays all available operations in the console application.
     * CODE STRUCTURE: Separating menu presentation into its own method avoids repeating menu-related statements inside the Main() method.
     * NAMING CONVENTION: ShowMenu follows PascalCase, which is the standard naming convention for methods in C#.
     * STATIC: This method is static because it belongs to the Program class and does not require an instance of that class.
     */
    private static void ShowMenu()
    {
        Console.WriteLine("\n==================================================");
        Console.WriteLine(" UNIVERSITY LIBRARY MANAGEMENT SYSTEM - MAIN MENU ");  
        Console.WriteLine("==================================================\n");        
        Console.WriteLine("1. Display all library items");
        Console.WriteLine("2. Display all available items");
        Console.WriteLine("3. Display all library members");
        Console.WriteLine("4. Borrow an item");
        Console.WriteLine("5. Return an item");
        Console.WriteLine("6. Display all Loans");
        Console.WriteLine("7. Display loans for a member");
        Console.WriteLine("8. Display overdue loans");
        Console.WriteLine("9. Change notification method");
        Console.WriteLine("0. Exit");
        Console.WriteLine("\n=========================================");
    }

    //Method ReadInt()
    private static int ReadInt(string prompt)
    {
        // Display the requested input message
        Console.Write(prompt);
        // Read and convert the user's input into an integer
        return int.Parse(Console.ReadLine() ?? string.Empty);
    }
    
}
