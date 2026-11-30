USE LibraryManagement; 
GO
-- Authors

-- Lấy thông tin tất cả các tác giả
CREATE OR ALTER PROC USP_GetAuthors
AS
BEGIN
    SELECT * FROM Authors
END
GO

-- Tìm kiếm tác giả theo từ khóa
CREATE OR ALTER PROC USP_SearchAuthors
@keyword NVARCHAR(100)
AS
BEGIN
    SELECT * FROM Authors
    WHERE AuthorName LIKE '%' + @keyword + '%'
END
GO

-- Thêm tác giả mới
CREATE OR ALTER PROC USP_AddAuthor
@authorName NVARCHAR(100)
AS
BEGIN
    INSERT INTO Authors(AuthorName) VALUES
    (
        @authorName
    )
END
GO

-- Cập nhật thông tin tác giả
CREATE OR ALTER PROC USP_UpdateAuthor
@authorId INT, @authorName NVARCHAR(100)
AS
BEGIN
    UPDATE Authors
    SET AuthorName = @authorName
    WHERE AuthorID = @authorId
END
GO

-- Xóa tác giả
CREATE OR ALTER PROC USP_DeleteAuthor
@authorId INT
AS
BEGIN
    DELETE FROM Authors
    WHERE AuthorID = @authorId
END
GO
