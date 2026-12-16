USE LibraryManagement;
GO

CREATE OR ALTER PROC USP_UpdateSetting
    @key VARCHAR(50),
    @value NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT OFF;

    UPDATE Settings
    SET SettingValue = @value
    WHERE SettingKey = @key;
END
GO

CREATE OR ALTER PROC USP_GetSettingValue
    @SettingKey VARCHAR(100)
AS
BEGIN
    SELECT SettingValue AS [Value]
    FROM Settings 
    WHERE SettingKey = @SettingKey;
END
GO