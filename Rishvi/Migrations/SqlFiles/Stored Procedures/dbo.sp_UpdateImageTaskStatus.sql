IF OBJECT_ID('sp_UpdateImageTaskStatus', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_UpdateImageTaskStatus
GO

CREATE PROCEDURE [dbo].[sp_UpdateImageTaskStatus]
    @TaskId NVARCHAR(100),
    @Status NVARCHAR(50),
    @ErrorMessage NVARCHAR(MAX) = NULL,
    @UpdatedAt DATETIME2 = NULL,
    @ApiURL NVARCHAR(MAX) = NULL,
    @ApiResponse NVARCHAR(MAX) = NULL,
    @ApiRequest NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE [dbo].[ImageProcessQueue]
    SET [TaskStatus] = @Status,
        [ErrorMessage] = @ErrorMessage,
        [UpdatedAt] = ISNULL(@UpdatedAt, GETUTCDATE()),
        [ApiUrl] = @ApiURL,
        [Response] = @ApiResponse,
        [Request] = @ApiRequest
    WHERE [Id] = @TaskId;
    
    -- Return the number of rows affected
    SELECT @@ROWCOUNT;
END
GO