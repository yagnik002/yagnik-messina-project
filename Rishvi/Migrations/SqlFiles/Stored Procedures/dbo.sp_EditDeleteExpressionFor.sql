IF OBJECT_ID('sp_EditDeleteExpressionFor', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_EditDeleteExpressionFor
GO


CREATE PROCEDURE [dbo].[sp_EditDeleteExpressionFor]
  @id UNIQUEIDENTIFIER,
  @deleteId UNIQUEIDENTIFIER
AS
  BEGIN
   
    UPDATE ExpressionBuilder
    SET    ExpressionForId = @id
    WHERE  ExpressionForId = @deleteId
    DELETE
    FROM   ExpressionFor
    WHERE  id = @deleteId
  END