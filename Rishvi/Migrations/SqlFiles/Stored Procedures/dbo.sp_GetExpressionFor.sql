IF OBJECT_ID('sp_GetExpressionFor', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetExpressionFor
GO

CREATE PROCEDURE [dbo].[sp_GetExpressionFor]
AS
BEGIN
   -- EC.Id,
   Select Name from ExpressionFor
   Where IsActive = 1
END
