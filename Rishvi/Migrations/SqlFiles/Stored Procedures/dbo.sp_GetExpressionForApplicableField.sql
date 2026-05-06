IF OBJECT_ID('sp_GetExpressionForApplicableField', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetExpressionForApplicableField
GO

CREATE PROCEDURE [dbo].[sp_GetExpressionForApplicableField]
AS
BEGIN
   Select ExpressionForApplicableField.Name,BaseTable,IdColumnName,NameColumnName,LookUpMaster.Name AS LookupMasterName 
   from ExpressionForApplicableField  
   LEFT JOIN LookUpMaster ON LookUpMaster.Id = ExpressionForApplicableField.LookupMasterId
   Where ExpressionForApplicableField.IsActive = 1  
END
