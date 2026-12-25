USE LibraryManagement;
GO

-- Nạp quỹ mô phỏng, không phải thanh toán thật.
CREATE OR ALTER PROC USP_DepositDemo
    @accountId INT,
    @amount DECIMAL(12,0)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @amount IS NULL OR @amount <= 0
        THROW 50001, N'Số tiền không hợp lệ!', 1;

    DECLARE @readerId INT;
    SELECT @readerId = UserID
    FROM Accounts
    WHERE AccountID = @accountId AND Role = 'Reader';

    IF @readerId IS NULL
        THROW 50002, N'Không tìm thấy độc giả!', 1;

    BEGIN TRANSACTION;
    UPDATE Users
    SET Balance = Balance + @amount
    WHERE UserID = @readerId;

    IF @@ROWCOUNT <> 1
        THROW 50003, N'Không cập nhật được số dư!', 1;

    INSERT INTO WalletTransactions (UserID, Amount, TransType, Note)
    VALUES (@readerId, @amount, 'Deposit', N'Nạp quỹ thử nghiệm');

    DECLARE @balance DECIMAL(12,0);
    SELECT @balance = Balance FROM Users WHERE UserID = @readerId;
    COMMIT TRANSACTION;

    SELECT @balance;
END
GO

-- Độc giả chỉ sửa thông tin của chính tài khoản đang đăng nhập.
CREATE OR ALTER PROC USP_UpdateOwnReaderProfile
    @accountId INT,
    @fullName NVARCHAR(100),
    @gender NVARCHAR(10),
    @birthDate NVARCHAR(10),
    @phoneNumber VARCHAR(15),
    @email NVARCHAR(100),
    @address NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    IF NULLIF(LTRIM(RTRIM(@fullName)), N'') IS NULL
       OR NULLIF(LTRIM(RTRIM(@email)), N'') IS NULL
        THROW 50004, N'Họ tên và email không được để trống!', 1;

    IF @gender NOT IN (N'', N'Nam', N'Nữ')
        THROW 50005, N'Giới tính không hợp lệ!', 1;

    DECLARE @date DATE = TRY_CONVERT(DATE, NULLIF(@birthDate, N''), 103);

    IF @birthDate <> N'' AND (@date IS NULL OR @date > CAST(GETDATE() AS DATE))
        THROW 50006, N'Ngày sinh không hợp lệ!', 1;

    UPDATE U
    SET FullName = @fullName,
        Gender = NULLIF(@gender, N''),
        BirthDate = @date,
        PhoneNumber = NULLIF(@phoneNumber, ''),
        Email = @email,
        Address = NULLIF(@address, N'')
    FROM Users U JOIN Accounts A ON A.UserID = U.UserID
    WHERE A.AccountID = @accountId AND A.Role = 'Reader';

    SELECT @@ROWCOUNT;
END
GO
