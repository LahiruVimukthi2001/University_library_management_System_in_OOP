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

How to run the application :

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

UniversityLibrarySystem
│
├── Models
│   ├── LibraryItem.cs
│   ├── Book.cs
│   ├── Journal.cs
│   ├── Member.cs
│   └── Loan.cs
│
├── Database
│   └── DatabaseConnection.cs
│
├── Services
│   ├── Library.cs
│   ├── BookService.cs
│   ├── MemberService.cs
│   └── LoanService.cs
│
├── Interfaces
│   └── INotifiable.cs
│
├── Forms
│   ├── DashboardForm.cs
│   ├── BookForm.cs
│   ├── MemberForm.cs
│   ├── LoanForm.cs
│   └── ReturnForm.cs
│
└── Program.cs