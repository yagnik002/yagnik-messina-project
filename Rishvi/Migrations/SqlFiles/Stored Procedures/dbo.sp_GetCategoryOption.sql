IF OBJECT_ID('sp_GetCategoryOption', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetCategoryOption
GO

CREATE PROCEDURE sp_GetCategoryOption
AS
BEGIN
   Select CO.CategoryOptionName ,STRING_AGG (LU.BrandName , ',') as CategoryName from CategoryOption as CO
   Inner JOin CategoryWiseCategoryOption as CW on CW.CategoryOptionId = CO.Id
   Inner Join LookUp as LU on LU.Id=CW.CategoryId
GROUP BY CO.CategoryOptionName 


END