Use LibraryManagement
go

CREATE PROC USP_ThongKeTrangChu
AS
BEGIN
SELECT
	(SELECT ISNULL(SUM(Quantity), 0) FROM Books) AS TongSach,
    (SELECT COUNT(*) FROM Accounts WHERE Role  = 'Reader') AS DocGia,
    (SELECT COUNT(*) FROM BorrowDetails) AS LuotMuon,
    (SELECT COUNT(*) FROM Books WHERE Quantity <= 5) AS SachSapHet
END
GO

CREATE OR ALTER PROC USP_ThongKeBieuDoTrangChu
    @CheDo VARCHAR(10)
AS
BEGIN
    IF @CheDo = '7DAYS'
    BEGIN
        SELECT CAST(br.BorrowDate AS DATE) AS MocThoiGian, COUNT(bd.BookID) AS SoLuong
        FROM BorrowRecords br
        JOIN BorrowDetails bd ON br.BorrowID = bd.BorrowID
        WHERE br.BorrowDate >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE))
        GROUP BY CAST(br.BorrowDate AS DATE);
    END
    ELSE IF @CheDo = '30DAYS'
    BEGIN
        SELECT CAST(br.BorrowDate AS DATE) AS MocThoiGian, COUNT(bd.BookID) AS SoLuong
        FROM BorrowRecords br
        JOIN BorrowDetails bd ON br.BorrowID = bd.BorrowID
        WHERE br.BorrowDate >= DATEADD(DAY, -29, CAST(GETDATE() AS DATE))
        GROUP BY CAST(br.BorrowDate AS DATE);
    END
    ELSE -- 'YEAR'
    BEGIN
        SELECT MONTH(br.BorrowDate) AS MocThoiGian, COUNT(bd.BookID) AS SoLuong
        FROM BorrowRecords br
        JOIN BorrowDetails bd ON br.BorrowID = bd.BorrowID
        WHERE YEAR(br.BorrowDate) = YEAR(GETDATE())
        GROUP BY MONTH(br.BorrowDate);
    END
END
GO

CREATE OR ALTER PROC USP_ThongBaoTrangChu
AS
BEGIN
    SELECT TOP 5 NoiDung FROM (
        SELECT 1 AS ThuTu,
               N'Phiếu mượn #' + CAST(BorrowID AS NVARCHAR(10)) + N' đã quá hạn trả (' + CONVERT(VARCHAR(10), DueDate, 103) + N')' AS NoiDung
        FROM BorrowRecords
        WHERE DueDate < CAST(GETDATE() AS DATE)

        UNION ALL

        SELECT 2 AS ThuTu,
               N'Sách "' + Title + N'" sắp hết (còn ' + CAST(Quantity AS NVARCHAR(10)) + N' cuốn)' AS NoiDung
        FROM Books
        WHERE Quantity <= 5
    ) AS ThongBao
    ORDER BY ThuTu;
END
GO