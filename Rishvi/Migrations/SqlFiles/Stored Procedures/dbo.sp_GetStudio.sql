IF OBJECT_ID('sp_GetStudio', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetStudio
GO

CREATE PROCEDURE sp_GetStudio
AS
BEGIN
Select * from StudioForm as SF
   Select SKU,ConsignmentId,UPC,Quantity,ConditionComment, 
   LU.BrandName as CategoryName,LU1.BrandName as Gender
   from StudioForm as SF
   Inner Join LookUp as LU on LU.Id = SF.CategoryId
   Inner Join LookUp as LU1 on LU1.Id = SF.GenderId
END