IF OBJECT_ID('sp_GetPendingShopifyTasks', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetPendingShopifyTasks
GO

CREATE PROCEDURE [dbo].[sp_GetPendingShopifyTasks]
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRANSACTION;
    
    BEGIN TRY
        -- Use CTE to ensure we select and update the same records
        WITH TasksToProcess AS (
            SELECT TOP 1
                [Id],
                [TaskType],
                [TaskStatus],
                [RetryCount],
                [TaskData],
                [Priority],
                [ErrorMessage],
                [CreatedAt],
                [UpdatedAt]
            FROM [dbo].[ShopifyProcessQueue] WITH (UPDLOCK, READPAST)
            WHERE ([TaskStatus] = 'Pending' OR [TaskStatus] = 'Failed')
              AND [RetryCount] < 3
            ORDER BY [Priority] ASC, [CreatedAt] ASC
        )
        -- Update the selected tasks and return the updated data
        UPDATE [dbo].[ShopifyProcessQueue]
        SET [TaskStatus] = 'InProgress',
            [RetryCount] = CASE 
                WHEN t.[TaskStatus] = 'Failed' THEN t.[RetryCount] + 1 
                ELSE t.[RetryCount] 
            END,
            [UpdatedAt] = GETUTCDATE()
        OUTPUT 
            INSERTED.[Id],
            INSERTED.[TaskType],
            INSERTED.[TaskStatus],
            INSERTED.[RetryCount],
            INSERTED.[TaskData],
            INSERTED.[Priority],
            INSERTED.[ErrorMessage],
            INSERTED.[CreatedAt],
            INSERTED.[UpdatedAt]
        FROM [dbo].[ShopifyProcessQueue] t
        INNER JOIN TasksToProcess cte ON t.[Id] = cte.[Id];
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END