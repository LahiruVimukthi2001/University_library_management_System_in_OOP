UNIVERSITY LIBRARY MANAGEMENT SYSTEM
====================================

OOP concepts demonstrated in this project Concept &	Where implemented:
Class and Object            All .cs classes and their instances
Encapsulation	            LibraryItem.cs, Member.cs
Constructor                 Book.cs, Journal.cs, Member.cs, Loan.cs
Constructor Overloading	    Member.cs
Inheritance              	Book.cs, Journal.cs
Abstraction                 LibraryItem.cs
Method Overriding	        Book.cs, Journal.cs
Interface	                INotifiable.cs
Polymorphism	            List<LibraryItem> and INotifiable
Collections          	    Library.cs
LINQ	                    Where(), FirstOrDefault()
Exception Handling          Program.cs
Custom Exception        	LibraryException.cs

========================================================================

Use these test cases to demonstrate that your system works correctly.
Test	Action	                            Expected result
TC01	Display all books and journals	    All five items displayed
TC02	Borrow Book ID 101	                Successful borrowing
TC03	Borrow Book ID 101 again	        LibraryException
TC04	Borrow three different items	    Successful borrowing
TC05	Borrow a fourth item	            LibraryException
TC06	Return a borrowed item	            Successful return
TC07	Return the same loan again	        LibraryException
TC08	Display available items	            Only available items displayed
TC09	Display member loans	            Selected member's loans displayed
TC10	Display overdue loans	            Overdue active loans displayed

For TC04 and TC05, use Member ID 1 and three different item IDs: 101, 102, and 103. Then try item 201.
For TC07, use the same Loan ID twice.

========================================================================

How to run the application
Step 1: Open Visual Studio Code.
Step 2: Open the terminal and create your project - dotnet new console -n UniversityLibrarySystem
Step 3: Open the project folder - cd UniversityLibrarySystem
Step 4: Create the folders:
                mkdir Models
                mkdir Interfaces
                mkdir Services
                mkdir Exceptions
Step 5: Create the .cs files and copy the relevant code into each file.
Step 6: Run the application.
                dotnet run

========================================================================

UniversityLibrarySystem/
│
├── Program.cs
│
├── Models/
│   ├── LibraryItem.cs
│   ├── Book.cs
│   ├── Journal.cs
│   ├── Member.cs
│   └── Loan.cs
│
├── Interfaces/
│   └── INotifiable.cs
│
├── Services/
│   ├── Library.cs
│   ├── EmailNotifier.cs
│   └── SmsNotifier.cs
│
└── Exceptions/
    └── LibraryException.cs

========================================================================

Book ID - 101 
Book ID - 102
Book ID - 103
Journal ID - 201
Journal ID - 202

Member ID - 1
Member ID - 2
Member ID - 3
Member ID - 4
Member ID - 5

========================================================================