USE LibraryManagement;
GO

-- Các cuốn 1 độc giả đang mượn chưa trả
CREATE OR ALTER PROCEDURE USP_GetUnreturnedDetails 
@readerId INT
AS
BEGIN
    SELECT d.DetailID, d.BorrowID, d.BookID, d.Quantity, d.ReturnDate, d.FineAmount,
           b.Title AS BookTitle, r.BorrowDate, r.DueDate
    FROM BorrowDetails d
    JOIN BorrowRecords r ON r.BorrowID = d.BorrowID
    JOIN Books b ON b.BookID = d.BookID
    WHERE r.UserID = @readerId AND d.ReturnDate IS NULL
    ORDER BY r.DueDate;
END
GO

-- Các cuốn chưa trả của 1 phiếu
CREATE OR ALTER PROCEDURE USP_GetUnreturnedDetailsByBorrowId 
@borrowId INT
AS
BEGIN
    SELECT d.DetailID, d.BorrowID, d.BookID, d.Quantity, d.ReturnDate, d.FineAmount,
           b.Title AS BookTitle, r.BorrowDate, r.DueDate
    FROM BorrowDetails d
    JOIN BorrowRecords r ON r.BorrowID = d.BorrowID
    JOIN Books b ON b.BookID = d.BookID
    WHERE d.BorrowID = @borrowId AND d.ReturnDate IS NULL;
END
GO

-- Các phiếu mượn chưa trả 
CREATE OR ALTER PROCEDURE USP_GetUnreturnedRecords
AS
BEGIN
    SELECT r.BorrowID, r.UserID, r.IssuedBy, r.BorrowDate, r.DueDate,
           u.FullName AS ReaderName, s.FullName AS IssuedByName
    FROM BorrowRecords r
    JOIN Users u ON u.UserID = r.UserID
    JOIN Users s ON s.UserID = r.IssuedBy
    WHERE EXISTS 
          (
              SELECT 1 
              FROM BorrowDetails d 
              WHERE d.BorrowID = r.BorrowID AND d.ReturnDate IS NULL
          )
END
GO

-- Phiếu mượn chưa trả của 1 độc giả
CREATE OR ALTER PROC USP_SearchUnreturnedRecordsByReader 
@keyword NVARCHAR(100)
AS
BEGIN
    SELECT r.BorrowID, r.UserID, r.IssuedBy, r.BorrowDate, r.DueDate,
           u.FullName AS ReaderName, s.FullName AS IssuedByName
    FROM BorrowRecords r
    JOIN Users u ON u.UserID = r.UserID
    JOIN Users s ON s.UserID = r.IssuedBy
    WHERE u.FullName LIKE '%' + @keyword + '%'
            AND EXISTS 
            (
                SELECT 1 
                FROM BorrowDetails d 
                WHERE d.BorrowID = r.BorrowID AND d.ReturnDate IS NULL
            )
END
GO

CREATE OR ALTER PROC USP_UpdateReturnStatus
@BorrowID INT
AS
BEGIN
    UPDATE BorrowDetails
    SET ReturnDate = GETDATE()
    WHERE BorrowID = @BorrowID;
END
GO

-- Trả sách: ghi ReturnDate + FineAmount, cộng lại Available, trừ phạt vào quỹ,
-- ghi WalletTransactions. Tất cả trong 1 transaction, lỗi thì THROW.
-- @detailIds: các DetailID cách nhau dấu phẩy, ví dụ '3,4,7'
-- Tiền phạt mỗi cuốn = số ngày trễ x FinePerDay (Settings). Quỹ không đủ thì chặn, không cho trả.
-- PROC này AI code
CREATE OR ALTER PROCEDURE USP_ReturnBooks
    @detailIds NVARCHAR(MAX), @returnDate DATE, @staffId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @returnDate = ISNULL(@returnDate, CAST(GETDATE() AS DATE));
    IF @returnDate > CAST(GETDATE() AS DATE)
        THROW 50020, N'Ngày trả không được sau hôm nay', 1;

    DECLARE @ids TABLE (DetailID INT PRIMARY KEY);
    INSERT INTO @ids (DetailID)
    SELECT DISTINCT CAST(value AS INT) FROM STRING_SPLIT(@detailIds, ',') WHERE LTRIM(RTRIM(value)) <> '';

    DECLARE @finePerDay DECIMAL(12,0) = ISNULL((SELECT TRY_CAST(SettingValue AS DECIMAL(12,0))
                                                FROM Settings WHERE SettingKey = 'FinePerDay'), 2000);

    -- Chỉ lấy các cuốn tồn tại và chưa trả, tính sẵn tiền phạt
    DECLARE @rows TABLE (DetailID INT PRIMARY KEY, UserID INT, BookID INT, Qty INT,
                         BorrowDate DATE, Fine DECIMAL(12,0));
    INSERT INTO @rows (DetailID, UserID, BookID, Qty, BorrowDate, Fine)
    SELECT d.DetailID, r.UserID, d.BookID, d.Quantity, r.BorrowDate,
           CASE WHEN @returnDate > r.DueDate
                THEN DATEDIFF(DAY, r.DueDate, @returnDate) * @finePerDay ELSE 0 END
    FROM BorrowDetails d
    JOIN BorrowRecords r ON r.BorrowID = d.BorrowID
    JOIN @ids i ON i.DetailID = d.DetailID
    WHERE d.ReturnDate IS NULL;

    IF NOT EXISTS (SELECT 1 FROM @ids)
        THROW 50021, N'Chưa chọn cuốn nào để trả', 1;
    IF (SELECT COUNT(*) FROM @ids) <> (SELECT COUNT(*) FROM @rows)
        THROW 50022, N'Có cuốn không tồn tại hoặc đã được trả', 1;
    IF EXISTS (SELECT 1 FROM @rows WHERE BorrowDate > @returnDate)
        THROW 50023, N'Ngày trả không được trước ngày mượn', 1;

    -- Tổng phạt theo từng độc giả
    DECLARE @totals TABLE (UserID INT PRIMARY KEY, Total DECIMAL(12,0));
    INSERT INTO @totals (UserID, Total)
    SELECT UserID, SUM(Fine) FROM @rows GROUP BY UserID;

    BEGIN TRANSACTION;
        IF EXISTS (SELECT 1 FROM Users u WITH (UPDLOCK) JOIN @totals t ON t.UserID = u.UserID
                   WHERE u.Balance < t.Total)
            THROW 50024, N'Số dư quỹ không đủ để trả tiền phạt', 1;

        UPDATE d SET d.ReturnDate = @returnDate, d.FineAmount = x.Fine
        FROM BorrowDetails d JOIN @rows x ON x.DetailID = d.DetailID;

        UPDATE b SET b.Available = b.Available + s.Qty
        FROM Books b
        JOIN (SELECT BookID, SUM(Qty) AS Qty FROM @rows GROUP BY BookID) s ON s.BookID = b.BookID;

        UPDATE u SET u.Balance = u.Balance - t.Total
        FROM Users u JOIN @totals t ON t.UserID = u.UserID
        WHERE t.Total > 0;

        INSERT INTO WalletTransactions (UserID, Amount, TransType, Note, CreatedBy)
        SELECT UserID, -Total, 'Fine', N'Phạt trả sách trễ', @staffId
        FROM @totals WHERE Total > 0;
    COMMIT TRANSACTION;
END
GO