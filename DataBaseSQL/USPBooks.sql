USE LibraryManagement; 
GO
-- Books

-- Lấy thông tin tất cả các sách
CREATE OR ALTER PROC USP_GetBooks
AS
BEGIN
    SELECT B.BookID, B.Title, B.PublishYear, B.Quantity, B.Available, B.Description, B.CreatedAt,
           B.CategoryID, B.AuthorID, B.PublisherID,
           C.CategoryName, A.AuthorName, P.PublisherName
    FROM Books B
    JOIN Categories C ON B.CategoryID = C.CategoryID
    JOIN Authors A ON B.AuthorID = A.AuthorID
    JOIN Publishers P ON B.PublisherID = P.PublisherID
END
GO

-- Tìm kiếm sách theo từ khóa
CREATE OR ALTER PROC USP_SearchBooks
@keyword NVARCHAR(200)
AS
BEGIN
    SELECT B.BookID, B.Title, B.PublishYear, B.Quantity, B.Available, B.Description, B.CreatedAt,
           B.CategoryID, B.AuthorID, B.PublisherID,
           C.CategoryName, A.AuthorName, P.PublisherName
    FROM Books B
    JOIN Categories C ON B.CategoryID = C.CategoryID
    JOIN Authors A ON B.AuthorID = A.AuthorID
    JOIN Publishers P ON B.PublisherID = P.PublisherID
    WHERE Title LIKE '%' + @keyword + '%'
            OR B.BookID LIKE '%' + @keyword + '%'
END
GO

CREATE OR ALTER PROC USP_GetBookById
@bookId INT
AS
BEGIN
    SELECT B.BookID, B.Title, B.PublishYear, B.Quantity, B.Available, B.Description, B.CreatedAt,
           B.CategoryID, B.AuthorID, B.PublisherID,
           C.CategoryName, A.AuthorName, P.PublisherName
    FROM Books B
    JOIN Categories C ON B.CategoryID = C.CategoryID
    JOIN Authors A ON B.AuthorID = A.AuthorID
    JOIN Publishers P ON B.PublisherID = P.PublisherID
    WHERE B.BookID = @bookId
END
GO

CREATE OR ALTER PROC USP_AddBook
    @title NVARCHAR(200),
    @categoryId INT,
    @authorId INT,
    @publisherId INT,
    @publishYear INT,
    @quantity INT
AS
BEGIN
    INSERT INTO Books(Title, CategoryID, AuthorID, PublisherID, PublishYear, Quantity, Available)
    VALUES (@title, @categoryId, @authorId, @publisherId, @publishYear, @quantity, @quantity)
END
GO

CREATE OR ALTER PROC USP_UpdateBook
@bookId INT,
@title NVARCHAR(200), @categoryId INT, @authorId INT, @publisherId INT,
@publishYear INT, @quantity INT
AS
BEGIN
    UPDATE Books
    SET 
        Title =@title,
        CategoryID  =@categoryId,
        AuthorID =@authorId,
        PublisherID =@publisherId,
        PublishYear =@publishYear,
        Quantity =@quantity
    WHERE BookID = @bookId
END
GO

--Xóa sách, trả false nếu sách đã có trong phiếu mượn	
CREATE OR ALTER PROC USP_DeleteBook
@bookId INT
AS
BEGIN
    IF EXISTS( SELECT 1 FROM Books WHERE BookID = @bookId AND Available < Quantity)
        SELECT 0 AS IsDelete
    ELSE
    BEGIN
        SELECT 1 AS IsDelete
        DELETE FROM Books
        WHERE BookID = @bookId
    END
END
GO

--CREATE OR ALTER PROC USP_GetBooksBorrowedByReader
--@readerId INT
--AS
--BEGIN
--END
--GO


-- Số cuốn còn trong kho của 1 sách
CREATE OR ALTER PROC USP_GetAvailable 
@bookId INT
AS
BEGIN
    SELECT Available FROM Books WHERE BookID = @bookId;
END
GO