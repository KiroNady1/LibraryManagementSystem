-- Library Management System Database Schema and Data Seed

-- Create Database (Optional, depending on your environment)
 CREATE DATABASE library;
 GO
 USE library;
 GO

-- ==========================================
-- 1. Create Tables
-- ==========================================

CREATE TABLE Publish_Agency (
    Agency_ID INT PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Year_Established INT,
    Address NVARCHAR(255)
);

CREATE TABLE Book (
    ISBN NVARCHAR(20) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Genre NVARCHAR(50),
    Author NVARCHAR(100),
    Price DECIMAL(10, 2),
    Book_Copies INT,
    Agency_ID INT,
    FOREIGN KEY (Agency_ID) REFERENCES Publish_Agency(Agency_ID)
);

CREATE TABLE Librarian (
    ID INT PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Shift NCHAR(10)
);

CREATE TABLE Trainee (
    Librarian_ID INT PRIMARY KEY,
    Name NVARCHAR(100),
    Age INT,
    FOREIGN KEY (Librarian_ID) REFERENCES Librarian(ID) ON DELETE CASCADE
);

CREATE TABLE Customer (
    SSN NVARCHAR(20) PRIMARY KEY,
    first_name NVARCHAR(50),
    last_name NVARCHAR(50),
    Address NVARCHAR(255)
);

CREATE TABLE Customer_Phone (
    SSN NVARCHAR(20),
    Phone_Number NVARCHAR(20),
    PRIMARY KEY (SSN, Phone_Number),
    FOREIGN KEY (SSN) REFERENCES Customer(SSN) ON DELETE CASCADE
);

CREATE TABLE Borrowing (
    Borrowing_ID INT PRIMARY KEY,
    Start_Date DATE,
    End_Date DATE,
    Is_Returned BIT,
    Customer_SSN NVARCHAR(20),
    Librarian_ID INT,
    Initiated_Date DATE,
    FOREIGN KEY (Customer_SSN) REFERENCES Customer(SSN),
    FOREIGN KEY (Librarian_ID) REFERENCES Librarian(ID)
);

CREATE TABLE Borrowing_Books (
    Borrowing_ID INT,
    Book_ISBN NVARCHAR(20),
    PRIMARY KEY (Borrowing_ID, Book_ISBN),
    FOREIGN KEY (Borrowing_ID) REFERENCES Borrowing(Borrowing_ID) ON DELETE CASCADE,
    FOREIGN KEY (Book_ISBN) REFERENCES Book(ISBN)
);

-- ==========================================
-- 2. Stored Procedures
-- ==========================================

GO
CREATE PROCEDURE sp_AddBorrowingTransaction
    @Borrowing_ID INT,
    @Start_Date DATE,
    @End_Date DATE,
    @Is_Returned BIT,
    @Customer_SSN NVARCHAR(20),
    @Librarian_ID INT,
    @Initiated_Date DATE,
    @Book_ISBN NVARCHAR(20)
AS
BEGIN
    BEGIN TRANSACTION;

    BEGIN TRY
        -- Insert into Borrowing
        INSERT INTO Borrowing (Borrowing_ID, Start_Date, End_Date, Is_Returned, Customer_SSN, Librarian_ID, Initiated_Date)
        VALUES (@Borrowing_ID, @Start_Date, @End_Date, @Is_Returned, @Customer_SSN, @Librarian_ID, @Initiated_Date);

        -- Insert into Borrowing_Books linking table
        INSERT INTO Borrowing_Books (Borrowing_ID, Book_ISBN)
        VALUES (@Borrowing_ID, @Book_ISBN);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- ==========================================
-- 3. Data Seeding
-- ==========================================

-- Publish Agency
INSERT INTO Publish_Agency (Agency_ID, Name, Year_Established, Address) VALUES 
(1, 'Penguin Random House', 2013, '1745 Broadway, New York, NY'),
(2, 'HarperCollins', 1989, '195 Broadway, New York, NY'),
(3, 'Macmillan Publishers', 1843, '120 Broadway, New York, NY');

-- Book
INSERT INTO Book (ISBN, Title, Genre, Author, Price, Book_Copies, Agency_ID) VALUES
('978-0131103627', 'The C Programming Language', 'Education', 'Brian W. Kernighan', 45.50, 10, 1),
('978-0201616224', 'The Pragmatic Programmer', 'Technology', 'Andrew Hunt', 39.99, 5, 2),
('978-0321356680', 'Effective Java', 'Education', 'Joshua Bloch', 50.00, 7, 3);

-- Librarian
INSERT INTO Librarian (ID, Name, Shift) VALUES
(101, 'Alice Smith', 'Morning   '),
(102, 'Bob Johnson', 'Evening   '),
(103, 'Charlie Brown', 'Night     ');

-- Trainee
INSERT INTO Trainee (Librarian_ID, Name, Age) VALUES
(101, 'David Lee', 22),
(102, 'Emma Watson', 24),
(103, 'Frank Ocean', 25);

-- Customer
INSERT INTO Customer (SSN, first_name, last_name, Address) VALUES
('SSN001', 'John', 'Doe', '123 Main St, NY'),
('SSN002', 'Jane', 'Smith', '456 Oak St, CA'),
('SSN003', 'Mike', 'Tyson', '789 Pine St, NV');

-- Customer_Phone
INSERT INTO Customer_Phone (SSN, Phone_Number) VALUES
('SSN001', '555-0101'),
('SSN002', '555-0202'),
('SSN003', '555-0303');

-- Borrowing
INSERT INTO Borrowing (Borrowing_ID, Start_Date, End_Date, Is_Returned, Customer_SSN, Librarian_ID, Initiated_Date) VALUES
(1001, '2023-01-01', '2023-01-15', 1, 'SSN001', 101, '2023-01-01'),
(1002, '2023-02-01', '2023-02-15', 0, 'SSN002', 102, '2023-02-01'),
(1003, '2023-03-01', '2023-03-15', 0, 'SSN003', 103, '2023-03-01');

-- Borrowing_Books
INSERT INTO Borrowing_Books (Borrowing_ID, Book_ISBN) VALUES
(1001, '978-0131103627'),
(1002, '978-0201616224'),
(1003, '978-0321356680');
