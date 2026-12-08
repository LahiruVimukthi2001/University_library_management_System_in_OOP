
CREATE DATABASE IF NOT EXISTS university_library;

USE university_library;

-- Library Items Table
CREATE TABLE LibraryItems (
    ItemId INT AUTO_INCREMENT PRIMARY KEY,
    Title VARCHAR(200) NOT NULL,
    AuthorOrPublisher VARCHAR(200) NOT NULL,
    ItemType VARCHAR(20) NOT NULL,
    ISBN VARCHAR(20) NULL,
    Volume INT NULL,
    IsAvailable BOOLEAN NOT NULL DEFAULT TRUE
);

-- Members Table
CREATE TABLE Members (
    MemberId INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(150) NOT NULL,
    Email VARCHAR(150),
    PhoneNumber VARCHAR(20)
);

-- Loans Table
CREATE TABLE Loans (
    LoanId INT AUTO_INCREMENT PRIMARY KEY,
    MemberId INT NOT NULL,
    ItemId INT NOT NULL,
    BorrowDate DATETIME NOT NULL,
    DueDate DATETIME NOT NULL,
    ReturnDate DATETIME NULL,

    CONSTRAINT FK_Loan_Member
        FOREIGN KEY (MemberId)
        REFERENCES Members(MemberId),

    CONSTRAINT FK_Loan_Item
        FOREIGN KEY (ItemId)
        REFERENCES LibraryItems(ItemId)
);

-- Sample Books
INSERT INTO LibraryItems
(Title, AuthorOrPublisher, ItemType, ISBN, IsAvailable)
VALUES
('C# Programming', 'John Smith', 'Book', '9780131103627', TRUE),
('Java Programming', 'James Gosling', 'Book', '9780134685991', TRUE),
('Database Systems', 'Thomas Connolly', 'Book', '9780321197849', TRUE);

-- Sample Journals
INSERT INTO LibraryItems
(Title, AuthorOrPublisher, ItemType, Volume, IsAvailable)
VALUES
('IT Research Journal', 'University Publisher', 'Journal', 5, TRUE),
('Computer Science Review', 'Academic Publisher', 'Journal', 3, TRUE);

-- Sample Members
INSERT INTO Members
(FullName, Email, PhoneNumber)
VALUES
('Kamal Perera', 'kamal@gmail.com', '0771234567'),
('Nimal Silva', 'nimal@gmail.com', '0711234567');
