USE LibraryManagement; 
GO
-- Readers

CREATE OR ALTER PROC USP_GetReaders
AS
BEGIN
    SELECT Users.UserID, FullName, BirthDate, Gender, PhoneNumber, Email, Address, Balance, CreatedAt
    FROM Users JOIN Accounts ON Accounts.UserID=Users.UserID
    WHERE Accounts.Role = 'Reader'
END
GO

CREATE OR ALTER PROC USP_GetReadersByFullName
@fullName NVARCHAR(100)
AS
BEGIN
    SELECT Users.UserID, FullName, BirthDate, Gender, PhoneNumber, Email, Address, Balance, CreatedAt
    FROM Users JOIN Accounts ON Accounts.UserID=Users.UserID
    WHERE Accounts.Role = 'Reader' AND FullName = @fullName
END
GO

CREATE OR ALTER PROC USP_GetReaderById
@readerId INT
AS
BEGIN
    SELECT Users.UserID, FullName, BirthDate, Gender, PhoneNumber, Email, Address, Balance, CreatedAt
    FROM Users JOIN Accounts ON Accounts.UserID=Users.UserID
    WHERE Accounts.Role = 'Reader' AND Users.UserID = @readerId
END
GO

CREATE OR ALTER PROC USP_SearchReaders
@keyword NVARCHAR(100)
AS
BEGIN
    SELECT Users.UserID, FullName, BirthDate, Gender, PhoneNumber, Email, Address, Balance, CreatedAt
    FROM Users JOIN Accounts ON Accounts.UserID=Users.UserID
    WHERE Accounts.Role = 'Reader' AND 
    (Users.UserID LIKE '%'+@keyword+'%' OR FullName LIKE '%'+@keyword+'%')
END
GO

--USP_AddReader
--@fullName NVARCHAR(100), @birthDate DATE, @gender NVARCHAR(10),
--@phoneNumber VARCHAR(15), @email NVARCHAR(100), @address NVARCHAR(200)


--USP_UpdateReader
--@readerId INT, @fullName NVARCHAR(100), @birthDate DATE , 
--@gender NVARCHAR(10), @phoneNumber VARCHAR(15), @email NVARCHAR(100), 
--@address NVARCHAR(200)

--USP_DeleteReader
--@readerId INT

-- Đã xây dựng UNIQUE làm giá trị mặc định trong DB
--CREATE OR ALTER PROC USP_IsEmailExists
--@email NVARCHAR(100), @excludeReaderId INT



CREATE OR ALTER PROC USP_GetBalance
@readerId INT
AS
BEGIN
    SELECT Balance FROM Users
    WHERE UserID = @readerId
END
GO

--USP_Deposit
--@readerId INT, @amount DECIMAL(12,0), @staffId INT

--USP_GetWalletHistory
--@readerId INT