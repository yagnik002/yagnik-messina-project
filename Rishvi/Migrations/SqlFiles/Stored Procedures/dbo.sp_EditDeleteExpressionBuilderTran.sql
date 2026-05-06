IF OBJECT_ID('sp_EditDeleteExpressionBuilderTran', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_EditDeleteExpressionBuilderTran
GO


CREATE PROCEDURE [dbo].[sp_EditDeleteExpressionBuilderTran]
  @id UNIQUEIDENTIFIER,
  @deleteId UNIQUEIDENTIFIER
AS
  BEGIN
   
    UPDATE ExpressionBuilderTran
    SET    ExpressionForApplicableFieldId = @id
    WHERE  ExpressionForApplicableFieldId = @deleteId
    DELETE
    FROM   ExpressionForApplicableField
    WHERE  id = @deleteId
  END
