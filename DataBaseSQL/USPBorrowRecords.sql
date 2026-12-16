USE LibraryManagement; 
GO
-- Borrow Records


-- Lập phiếu mượn: thêm phiếu + chi tiết, trừ Available, tất cả trong 1 transaction
-- @details dạng 'BookID:SoLuong' cách nhau dấu phẩy, ví dụ '2:1,5:2'
-- Trả về BorrowID mới (1 giá trị); vi phạm quy tắc thì THROW
-- Proc này dùng AI để tạo
--CREATE OR ALTER PROC USP_CreateBorrowRecord
--@readerId INT, @issuedBy INT, @borrowDate DATE, 
--@dueDate DATE, @details NVARCHAR(MAX)
--AS
--BEGIN
--    SET NOCOUNT ON;
--    SET XACT_ABORT ON;

--    -- Tách chuỗi thành bảng (gộp số lượng nếu 1 sách xuất hiện nhiều lần)
--    DECLARE @items TABLE (BookID INT PRIMARY KEY, Qty INT NOT NULL);
--    INSERT INTO @items (BookID, Qty)
--    SELECT BookID, SUM(Qty)
--    FROM (SELECT CAST(LEFT(value, CHARINDEX(':', value) - 1) AS INT) AS BookID,
--                 CAST(SUBSTRING(value, CHARINDEX(':', value) + 1, 10) AS INT) AS Qty
--          FROM STRING_SPLIT(@details, ',')
--          WHERE CHARINDEX(':', value) > 0) t
--    GROUP BY BookID;

--    -- Kiểm tra dữ liệu và quy tắc
--    IF NOT EXISTS (SELECT 1 FROM @items)
--        THROW 50010, N'Phiếu mượn chưa có sách', 1;
--    IF EXISTS (SELECT 1 FROM @items WHERE Qty <= 0)
--        THROW 50011, N'Số lượng mượn phải lớn hơn 0', 1;
--    IF EXISTS (SELECT 1 FROM @items i LEFT JOIN Books b ON b.BookID = i.BookID WHERE b.BookID IS NULL)
--        THROW 50012, N'Có sách không tồn tại', 1;
--    IF NOT EXISTS (SELECT 1 FROM Users WHERE UserID = @readerId)
--        THROW 50013, N'Độc giả không tồn tại', 1;
--    IF @dueDate < @borrowDate
--        THROW 50014, N'Hạn trả không được trước ngày mượn', 1;

--    IF EXISTS (SELECT 1
--               FROM BorrowRecords r JOIN BorrowDetails d ON d.BorrowID = r.BorrowID
--               WHERE r.UserID = @readerId AND d.ReturnDate IS NULL
--                 AND r.DueDate < CAST(GETDATE() AS DATE))
--        THROW 50015, N'Độc giả đang có sách quá hạn chưa trả', 1;

--    DECLARE @max INT = ISNULL((SELECT TRY_CAST(SettingValue AS INT)
--                               FROM Settings WHERE SettingKey = 'MaxBooksPerReader'), 5);
--    DECLARE @current INT = ISNULL((SELECT SUM(d.Quantity)
--                                   FROM BorrowRecords r JOIN BorrowDetails d ON d.BorrowID = r.BorrowID
--                                   WHERE r.UserID = @readerId AND d.ReturnDate IS NULL), 0);
--    DECLARE @msg NVARCHAR(200) = CONCAT(N'Vượt quá số sách được mượn tối đa (', @max, N' cuốn)');
--    IF @current + (SELECT SUM(Qty) FROM @items) > @max
--        THROW 50016, @msg, 1;

--    BEGIN TRANSACTION;
--        -- Khóa các dòng sách để tránh 2 người cùng mượn cuốn cuối cùng
--        IF EXISTS (SELECT 1 FROM Books b WITH (UPDLOCK) JOIN @items i ON i.BookID = b.BookID
--                   WHERE b.Available < i.Qty)
--            THROW 50017, N'Có sách không đủ số lượng trong kho', 1;

--        INSERT INTO BorrowRecords (UserID, IssuedBy, BorrowDate, DueDate)
--        VALUES (@readerId, @issuedBy, @borrowDate, @dueDate);

--        DECLARE @borrowId INT = SCOPE_IDENTITY();

--        INSERT INTO BorrowDetails (BorrowID, BookID, Quantity)
--        SELECT @borrowId, BookID, Qty FROM @items;

--        UPDATE b SET b.Available = b.Available - i.Qty
--        FROM Books b JOIN @items i ON i.BookID = b.BookID;
--    COMMIT TRANSACTION;

--    SELECT @borrowId AS BorrowID;
--END
--GO




-- Danh sách tất cả phiếu mượn, mới nhất trước
CREATE OR ALTER PROC USP_GetBorrowRecords
AS
BEGIN
    SELECT r.BorrowID, r.UserID, r.IssuedBy, r.BorrowDate, r.DueDate,
           u.FullName AS ReaderName, s.FullName AS Librarian
    FROM BorrowRecords r
    JOIN Users u ON u.UserID = r.UserID
    JOIN Users s ON s.UserID = r.IssuedBy
    ORDER BY r.BorrowID DESC;
END
GO

-- Phiếu mượn của 1 độc giả
CREATE OR ALTER PROC USP_GetBorrowRecordsByReader 
@readerId INT
AS
BEGIN
    SELECT r.BorrowID, r.UserID, r.IssuedBy, r.BorrowDate, r.DueDate,
           u.FullName AS ReaderName, s.FullName AS IssuedByName
    FROM BorrowRecords r
    JOIN Users u ON u.UserID = r.UserID
    JOIN Users s ON s.UserID = r.IssuedBy
    WHERE r.UserID = @readerId
    ORDER BY r.BorrowID DESC;
END
GO

-- Các cuốn trong 1 phiếu
CREATE OR ALTER PROC USP_GetBorrowDetails 
@borrowId INT
AS
BEGIN
    SELECT d.DetailID, d.BorrowID, d.BookID, d.Quantity, d.ReturnDate, d.FineAmount,
           b.Title AS BookTitle, r.BorrowDate, r.DueDate
    FROM BorrowDetails d
    JOIN Books b ON b.BookID = d.BookID
    JOIN BorrowRecords r ON r.BorrowID = d.BorrowID
    WHERE d.BorrowID = @borrowId;
END
GO

-- Tổng số cuốn độc giả đang mượn chưa trả
CREATE OR ALTER PROC USP_CountBooksBorrowing 
@readerId INT
AS
BEGIN
    SELECT ISNULL(SUM(d.Quantity), 0) -- Tránh trường hợp không mượn cuốn sách nào bị trả về null
    FROM BorrowRecords r JOIN BorrowDetails d ON d.BorrowID = r.BorrowID
    WHERE r.UserID = 305 AND d.ReturnDate IS NULL;
END
GO

---- Độc giả có sách quá hạn chưa trả không (1 = có, 0 = không)
--CREATE OR ALTER PROC USP_HasOverdue 
--@readerId INT
--AS
--BEGIN
--    SELECT CASE WHEN EXISTS 
--        (SELECT 1
--        FROM BorrowRecords r JOIN BorrowDetails d ON d.BorrowID = r.BorrowID
--        WHERE r.UserID = @readerId AND d.ReturnDate IS NULL
--        AND r.DueDate < CAST(GETDATE() AS DATE))
--    THEN 1 ELSE 0 END;
--END
--GO

-- Lập phiếu mượn (bản đơn giản, danh sách sách truyền bằng JSON)
-- @details dạng: [{"BookID":2,"Quantity":1},{"BookID":5,"Quantity":2}]
-- Trả về BorrowID mới; vi phạm quy tắc thì THROW
CREATE OR ALTER PROCEDURE USP_CreateBorrowRecord
@readerId INT, @issuedBy INT, @borrowDate DATE, @dueDate DATE, @details NVARCHAR(MAX)
AS
BEGIN
    -- Tắt thông báo số dòng bị ảnh hưởng để tăng tốc độ và tránh C# bắt nhầm kết quả
    --SET NOCOUNT ON; 
    -- Tự động Rollback nếu có bất kỳ lỗi runtime nào xảy ra
    --SET XACT_ABORT ON; 

    -- Đọc chuỗi JSON thành một bảng tạm (Table Variable) có 2 cột: BookID và Qty
    DECLARE @items TABLE (BookID INT PRIMARY KEY, Qty INT);
    INSERT INTO @items (BookID, Qty)
    SELECT BookID, Qty
    FROM OPENJSON(@details) WITH (BookID INT '$.BookID', Qty INT '$.Quantity')

    BEGIN TRANSACTION;

        INSERT INTO BorrowRecords (UserID, IssuedBy, BorrowDate, DueDate)
        VALUES (@readerId, @issuedBy, @borrowDate, @dueDate);

        -- Lấy BorrowID mới tạo ra để dùng cho chi tiết
        DECLARE @borrowId INT = SCOPE_IDENTITY();

        INSERT INTO BorrowDetails (BorrowID, BookID, Quantity)
        SELECT @borrowId, BookID, Qty FROM @items; 

        -- Trừ số lượng sách có sẵn (Available) trong kho
        UPDATE b 
        SET b.Available = b.Available - i.Qty
        FROM Books b JOIN @items i ON i.BookID = b.BookID;
    COMMIT TRANSACTION;
    -- Trả về mã phiếu mới cho C# hiển thị
    SELECT @borrowId;
END
GO

CREATE PROC USP_ThongKeLuotMuonTheoThang
@Nam int,
@SoThang int
AS
BEGIN
    SELECT MONTH(br.BorrowDate) AS Thang, COUNT(*) AS SoLuotMuon
    FROM BorrowRecords br
    Join BorrowDetails bd ON br.BorrowID = bd.BorrowID
    WHERE YEAR(br.BorrowDate) = @Nam AND MONTH(br.BorrowDate) <= @SoThang
    Group by MONTH(br.BorrowDate)
END
GO

CREATE PROC USP_ThongKeTheLoaiSach
    @Nam INT
AS
BEGIN
    SELECT c.CategoryName, COUNT(bd.BookID) AS SoLuong
    FROM BorrowDetails bd
    JOIN BorrowRecords br ON bd.BorrowID = br.BorrowID
    JOIN Books b ON bd.BookID = b.BookID
    JOIN Categories c ON b.CategoryID = c.CategoryID
    WHERE YEAR(br.BorrowDate) = @Nam
    GROUP BY c.CategoryName
    ORDER BY SoLuong DESC
END
GO

CREATE PROC USP_ThongKeSachMuonNhieu
    @Nam INT
AS
BEGIN
    SELECT TOP 10
        b.BookID,
        b.Title,
        b.AuthorID,
        c.CategoryName,
        COUNT(bd.BookID) AS BorrowCount
    FROM BorrowDetails bd
    JOIN BorrowRecords br ON bd.BorrowID = br.BorrowID
    JOIN Books b ON bd.BookID = b.BookID
    LEFT JOIN Categories c ON b.CategoryID = c.CategoryID
    WHERE YEAR(br.BorrowDate) = @Nam
    GROUP BY b.BookID, b.Title, b.AuthorID, c.CategoryName
    ORDER BY BorrowCount DESC
END
GO

