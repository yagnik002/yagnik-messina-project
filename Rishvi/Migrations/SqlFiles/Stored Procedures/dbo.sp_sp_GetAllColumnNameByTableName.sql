IF OBJECT_ID('sp_GetAllColumnNameByTableName', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetAllColumnNameByTableName
GO

CREATE PROCEDURE [dbo].[sp_GetAllColumnNameByTableName]
    @TableName NVARCHAR(250)
AS
BEGIN
   SELECT COLUMN_NAME AS ColumnName
	FROM INFORMATION_SCHEMA.COLUMNS
	WHERE TABLE_NAME = @TableName
END
