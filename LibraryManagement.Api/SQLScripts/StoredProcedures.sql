-- Add a new book
CREATE PROCEDURE sp_AddBook
    @Title NVARCHAR(200),
    @Author NVARCHAR(200),
    @Copies INT
AS
BEGIN
    INSERT INTO Books (Title, Author, AvailableCopies)
    VALUES (@Title, @Author, @Copies);
END
GO

-- Remove a book
CREATE PROCEDURE sp_RemoveBook
    @BookId INT
AS
BEGIN
    DELETE FROM Books WHERE BookId = @BookId;
END
GO

-- Borrow a book
CREATE PROCEDURE [dbo].[sp_BorrowBook]
	@BorrowId UNIQUEIDENTIFIER,
    @ClientId INT,
    @BookId INT,
    @DueDate DATETIME = NULL
AS
BEGIN
    BEGIN TRANSACTION;

    IF NOT EXISTS (SELECT 1 FROM Books WHERE BookId = @BookId AND AvailableCopies > 0)
        THROW 50001, 'Book not available', 1;

    UPDATE Books
    SET AvailableCopies = AvailableCopies - 1
    WHERE BookId = @BookId;

    INSERT INTO BorrowedBooks (BorrowId, ClientId, BookId, DueDate, BorrowDate, BorrowStatus)
    VALUES (@BorrowId, @ClientId, @BookId, ISNULL(@DueDate, DATEADD(DAY, 14, GETDATE())), GETDATE(), 1);

    COMMIT TRANSACTION;
END
GO

-- Return a borrowed book
CREATE PROCEDURE [dbo].[sp_ReturnBook]
    @BorrowId UniqueIdentifier
AS
BEGIN
    DECLARE @BookId INT;
    SELECT @BookId = BookId FROM BorrowedBooks WHERE BorrowId = @BorrowId;

	IF NOT EXISTS (
        SELECT 1
        FROM BorrowedBooks
        WHERE BookId = @BookId AND BorrowStatus = 2
    )
    BEGIN
        UPDATE Books
        SET AvailableCopies = AvailableCopies + 1
        WHERE BookId = @BookId;

		UPDATE BorrowedBooks
		SET 
		ReturnDate = GETDATE(),
		BorrowStatus = 2
		WHERE BorrowId = @BorrowId;
    END
END
GO
