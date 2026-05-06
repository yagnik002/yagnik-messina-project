IF OBJECT_ID('sp_InsertShopifyProcessData', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_InsertShopifyProcessData
GO

CREATE PROCEDURE [dbo].[sp_InsertShopifyProcessData]
    @FilePath nvarchar(max),
    @ProcessType nvarchar(max),
    @TotalProcessedRecords int,
    @StartDate DateTime,
    @EndDate DateTime,
    @ShopifyProcessQueueId uniqueidentifier
AS
BEGIN
    INSERT INTO [dbo].[ShopifyProcessData] (
            Id,
            ProcessDataFilePath,
            ProcessType,
            TotalProcessedRecords,
            StartDate,
            EndDate,
            CreatedAt,
            UpdatedAt,
            ShopifyProcessQueueId
        )
        VALUES (
            NEWID(),
            @FilePath,
            @ProcessType,
            @TotalProcessedRecords,
            @StartDate,
            @EndDate,
            GETDATE(),
            GETDATE(),
            @ShopifyProcessQueueId
        )
END
