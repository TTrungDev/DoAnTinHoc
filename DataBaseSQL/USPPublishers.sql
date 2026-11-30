USE LibraryManagement; 
GO
-- Publishers

-- Lấy thông tin tất cả các nhà xuất bản
CREATE OR ALTER PROC USP_GetPublishers
AS
BEGIN
    SELECT * FROM Publishers
END
GO

-- Tìm kiếm nhà xuất bản theo từ khóa
CREATE OR ALTER PROC USP_SearchPublishers
@keyword NVARCHAR(100)
AS
BEGIN
    SELECT * FROM Publishers
    WHERE PublisherName LIKE '%' + @keyword + '%'
END
GO

-- Thêm nhà xuất bản mới
CREATE OR ALTER PROC USP_AddPublisher
@publisherName NVARCHAR(100)
AS
BEGIN
    INSERT INTO Publishers(PublisherName) VALUES
    (
        @publisherName
    )
END
GO

-- Cập nhật thông tin nhà xuất bản
CREATE OR ALTER PROC USP_UpdatePublisher
@publisherId INT, @publisherName NVARCHAR(100)
AS
BEGIN
    UPDATE Publishers
    SET PublisherName = @publisherName
    WHERE PublisherId = @publisherId
END
GO

-- Xóa nhà xuất bản
CREATE OR ALTER PROC USP_DeletePublisher
@publisherId INT
AS
BEGIN
    DELETE FROM Publishers
    WHERE PublisherId = @publisherId 
END
GO

-- Kiểm tra xem tên nhà xuất bản đã tồn tại trong bảng Publishers hay chưa
CREATE OR ALTER PROC USP_IsPublisherNameExists
@publisherName NVARCHAR(100)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Publishers WHERE PublisherName = @publisherName)
        SELECT 1 AS IsExists
    ELSE
        SELECT 0 AS IsExists
END
GO
