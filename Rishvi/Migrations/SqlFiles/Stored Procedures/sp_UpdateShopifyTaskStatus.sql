IF OBJECT_ID('sp_UpdateShopifyTaskStatus', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_UpdateShopifyTaskStatus
GO

CREATE PROCEDURE [dbo].[sp_UpdateShopifyTaskStatus]
    @TaskId NVARCHAR(100),
    @Status NVARCHAR(50),
    @ErrorMessage NVARCHAR(MAX) = NULL,
    @UpdatedAt DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE [dbo].[ShopifyProcessQueue]
    SET [TaskStatus] = @Status,
        [ErrorMessage] = @ErrorMessage,
        [UpdatedAt] = ISNULL(@UpdatedAt, GETUTCDATE())
    WHERE [Id] = @TaskId;
    
    -- Return the number of rows affected
    SELECT @@ROWCOUNT;
END
