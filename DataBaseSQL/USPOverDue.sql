USE LibraryManagement;
GO

-- Toàn bộ sách quá hạn chưa trả
CREATE OR ALTER PROCEDURE USP_GetOverdueList
AS
BEGIN
    SELECT r.BorrowID, r.UserID, r.IssuedBy, r.BorrowDate, r.DueDate,
           u.FullName AS ReaderName, s.FullName AS IssuedByName, 
           DATEDIFF(DAY, r.DueDate, GETDATE()) AS DaysLate
           --,d.FineAmount
    FROM BorrowRecords r
        --join BorrowDetails d on d.BorrowID = r.BorrowID
        JOIN Users u ON u.UserID = r.UserID
        JOIN Users s ON s.UserID = r.IssuedBy
    WHERE EXISTS 
          (
              SELECT 1 
              FROM BorrowDetails d 
              WHERE d.BorrowID = r.BorrowID AND d.ReturnDate IS NULL
                    AND r.DueDate < GETDATE()
          )
END
GO

-- Tìm kiếm sách quá hạn chưa trả theo tên độc giả
CREATE OR ALTER PROCEDURE USP_SearchOverdueByReader
@keyword NVARCHAR(100)
AS
BEGIN
   SELECT r.BorrowID, r.UserID, r.IssuedBy, r.BorrowDate, r.DueDate,
           u.FullName AS ReaderName, s.FullName AS IssuedByName, 
           DATEDIFF(DAY, r.DueDate, GETDATE()) AS DaysLate
           --,d.FineAmount
    FROM BorrowRecords r
        --join BorrowDetails d on d.BorrowID = r.BorrowID
        JOIN Users u ON u.UserID = r.UserID
        JOIN Users s ON s.UserID = r.IssuedBy
    WHERE EXISTS 
          (
              SELECT 1 
              FROM BorrowDetails d 
              WHERE d.BorrowID = r.BorrowID AND d.ReturnDate IS NULL
                    AND r.DueDate < GETDATE()
                    AND u.FullName LIKE '%' + @keyword + '%'
          )

END
GO

-- Cập nhật tiền phạt cho sách quá hạn chưa trả
CREATE OR ALTER PROC USP_UpdateFineForOverdue
AS
BEGIN
    UPDATE BorrowDetails
    SET FineAmount = DATEDIFF(DAY, r.DueDate, GETDATE()) * 1000 -- Giả sử tiền phạt là 1000 VNĐ/ngày
    FROM BorrowDetails d
        JOIN BorrowRecords r ON d.BorrowID = r.BorrowID
    WHERE d.ReturnDate IS NULL AND r.DueDate < GETDATE()
END