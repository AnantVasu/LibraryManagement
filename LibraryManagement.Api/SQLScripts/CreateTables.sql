-- Create Roles table
CREATE TABLE Roles (
    RoleId INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(50) NOT NULL
);

-- Insert default roles
INSERT INTO Roles (Name) VALUES ('Client'), ('Librarian');

-- Create Clients (Users) table
CREATE TABLE Clients (
    ClientId INT PRIMARY KEY IDENTITY,
    FullName NVARCHAR(100) NOT NULL,
    RoleId INT NOT NULL FOREIGN KEY REFERENCES Roles(RoleId)
);

-- Create Books table
CREATE TABLE Books (
    BookId INT PRIMARY KEY IDENTITY,
    Title NVARCHAR(200) NOT NULL,
    Author NVARCHAR(200) NOT NULL,
    AvailableCopies INT NOT NULL
);

-- Create BorrowedBooks table
CREATE TABLE BorrowedBooks (
    ClientId INT NOT NULL FOREIGN KEY REFERENCES Clients(ClientId),
    BookId INT NOT NULL FOREIGN KEY REFERENCES Books(BookId),
    BorrowDate DATETIME NOT NULL DEFAULT GETDATE(),
    DueDate DATETIME NOT NULL DEFAULT DATEADD(DAY, 14, GETDATE()),
    ReturnDate DATETIME NULL,
	BorrowStatus NCHAR(10) NULL,
	BorrowId UNIQUEIDENTIFIER NOT NULL,
);
