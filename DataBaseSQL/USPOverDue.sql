USE LibraryManagement;
GO

-- Sách quá hạn chưa trả, lọc theo tên độc giả hoặc tên sách (từ khóa rỗng = lấy hết)
-- DaysLate và FineAmount tính bằng query, không lưu cứng. Phạt mỗi cuốn = DaysLate x FinePerDay
CREATE OR ALTER PROCEDURE USP_SearchOverdue 
@keyword NVARCHAR(100)
AS
BEGIN
    DECLARE @today DATE = CAST(GETDATE() AS DATE);
    DECLARE @finePerDay DECIMAL(12,0) = ISNULL((SELECT TRY_CAST(SettingValue AS DECIMAL(12,0))
                                                FROM Settings WHERE SettingKey = 'FinePerDay'), 2000);

    SELECT u.UserID, u.FullName, u.PhoneNumber, b.Title, r.DueDate,
           DATEDIFF(DAY, r.DueDate, @today) AS DaysLate,
           DATEDIFF(DAY, r.DueDate, @today) * @finePerDay AS FineAmount
    FROM BorrowDetails d
    JOIN BorrowRecords r ON r.BorrowID = d.BorrowID
    JOIN Users u ON u.UserID = r.UserID
    JOIN Books b ON b.BookID = d.BookID
    WHERE d.ReturnDate IS NULL
      AND r.DueDate < @today
      AND (u.FullName LIKE N'%' + @keyword + N'%' OR b.Title LIKE N'%' + @keyword + N'%')
    ORDER BY DaysLate DESC, u.FullName;
END
GO

-- Toàn bộ sách quá hạn chưa trả
CREATE OR ALTER PROCEDURE USP_GetOverdueList
AS
BEGIN
    EXEC USP_SearchOverdue @keyword = N''; -- Tận dụng hàm đã có :)))
END
GO