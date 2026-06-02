CREATE PROCEDURE [dbo].[spUnlockUser]
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    UPDATE Users
    SET
        IsLocked = 0,
        FailedLoginAttempts = 0
    WHERE Id = @UserId
END